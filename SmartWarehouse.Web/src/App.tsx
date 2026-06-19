import {
  Add,
  Delete,
  Edit,
  Inventory2,
  LocalShipping,
  MoveToInbox,
  Outbox,
  Refresh,
  Search,
  Warehouse
} from '@mui/icons-material';
import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  Chip,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  FormControl,
  Grid,
  IconButton,
  InputAdornment,
  InputLabel,
  MenuItem,
  Paper,
  Select,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TablePagination,
  TableRow,
  TextField,
  Tooltip,
  Typography
} from '@mui/material';
import { useCallback, useEffect, useMemo, useState } from 'react';
import { warehouseApi } from './api';
import { integerOnlyUnits, Location, Product, Stock, Summary, Transaction, Unit, unitOptions } from './types';

const defaultCompanyId = 'ACME-LOJISTIK';

const emptySummary: Summary = {
  productCount: 0,
  locationCount: 0,
  totalStockRows: 0,
  lowStockCount: 0,
  totalQuantity: 0
};

const emptyProduct = (companyId: string): Partial<Product> & { companyId: string } => ({
  companyId,
  productCode: '',
  productName: '',
  category: '',
  unit: 'Adet',
  minimumStock: 0
});

const emptyLocation = (companyId: string): Partial<Location> & { companyId: string } => ({
  companyId,
  zone: '',
  aisle: '',
  shelf: '',
  capacity: 1,
  capacityUnit: 'Adet'
});

function App() {
  const [companyId, setCompanyId] = useState(defaultCompanyId);
  const [summary, setSummary] = useState<Summary>(emptySummary);
  const [stocks, setStocks] = useState<Stock[]>([]);
  const [products, setProducts] = useState<Product[]>([]);
  const [locations, setLocations] = useState<Location[]>([]);
  const [transactions, setTransactions] = useState<Transaction[]>([]);
  const [page, setPage] = useState(0);
  const [pageSize, setPageSize] = useState(25);
  const [totalCount, setTotalCount] = useState(0);
  const [search, setSearch] = useState('');
  const [unitFilter, setUnitFilter] = useState('');
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [productDialog, setProductDialog] = useState(false);
  const [locationDialog, setLocationDialog] = useState(false);
  const [moveDialog, setMoveDialog] = useState<'entry' | 'exit' | null>(null);
  const [deleteTarget, setDeleteTarget] = useState<{ type: 'product' | 'location'; id: number; label: string } | null>(null);
  const [productForm, setProductForm] = useState(emptyProduct(defaultCompanyId));
  const [locationForm, setLocationForm] = useState(emptyLocation(defaultCompanyId));
  const [moveForm, setMoveForm] = useState({
    productId: 0,
    warehouseLocationId: 0,
    quantity: 1,
    unit: 'Adet' as Unit,
    note: ''
  });

  const selectedProduct = useMemo(
    () => products.find((product) => product.id === moveForm.productId),
    [moveForm.productId, products]
  );

  const quantityError = useMemo(() => {
    if (moveForm.quantity <= 0 || Number.isNaN(moveForm.quantity)) {
      return 'Miktar pozitif sayısal değer olmalıdır.';
    }

    if (integerOnlyUnits.includes(moveForm.unit) && !Number.isInteger(moveForm.quantity)) {
      return `${moveForm.unit} birimi için tam sayı girilmelidir.`;
    }

    return '';
  }, [moveForm.quantity, moveForm.unit]);

  const loadData = useCallback(async () => {
    if (!companyId.trim()) {
      setError('CompanyId zorunludur.');
      return;
    }

    setLoading(true);
    setError(null);
    try {
      const [summaryData, stockData, productData, locationData, transactionData] = await Promise.all([
        warehouseApi.getSummary(companyId),
        warehouseApi.getStocks(companyId, page + 1, pageSize, search, unitFilter),
        warehouseApi.getProducts(companyId),
        warehouseApi.getLocations(companyId),
        warehouseApi.getTransactions(companyId)
      ]);
      setSummary(summaryData);
      setStocks(stockData.data);
      setTotalCount(stockData.totalCount);
      setProducts(productData);
      setLocations(locationData);
      setTransactions(transactionData);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Veri yüklenirken hata oluştu.');
    } finally {
      setLoading(false);
    }
  }, [companyId, page, pageSize, search, unitFilter]);

  useEffect(() => {
    void loadData();
  }, [loadData]);

  useEffect(() => {
    if (selectedProduct) {
      setMoveForm((current) => ({ ...current, unit: selectedProduct.unit }));
    }
  }, [selectedProduct]);

  const saveProduct = async () => {
    await warehouseApi.saveProduct(productForm);
    setProductDialog(false);
    setMessage('Ürün kaydedildi.');
    await loadData();
  };

  const saveLocation = async () => {
    await warehouseApi.saveLocation(locationForm);
    setLocationDialog(false);
    setMessage('Lokasyon kaydedildi.');
    await loadData();
  };

  const moveStock = async () => {
    if (!moveDialog || quantityError) {
      return;
    }

    await warehouseApi.moveStock({ ...moveForm, companyId, type: moveDialog });
    setMoveDialog(null);
    setMessage(moveDialog === 'entry' ? 'Stok girişi tamamlandı.' : 'Stok çıkışı tamamlandı.');
    await loadData();
  };

  const confirmDelete = async () => {
    if (!deleteTarget) {
      return;
    }

    if (deleteTarget.type === 'product') {
      await warehouseApi.deleteProduct(deleteTarget.id, companyId);
    } else {
      await warehouseApi.deleteLocation(deleteTarget.id, companyId);
    }

    setDeleteTarget(null);
    setMessage('Kayıt soft delete ile silindi.');
    await loadData();
  };

  const openMove = (type: 'entry' | 'exit', stock?: Stock) => {
    const product = stock ? products.find((item) => item.id === stock.productId) : products[0];
    setMoveForm({
      productId: stock?.productId ?? product?.id ?? 0,
      warehouseLocationId: stock?.warehouseLocationId ?? locations[0]?.id ?? 0,
      quantity: 1,
      unit: stock?.unit ?? product?.unit ?? 'Adet',
      note: ''
    });
    setMoveDialog(type);
  };

  return (
    <Box className="app-shell">
      <Paper className="topbar" elevation={0}>
        <Stack direction={{ xs: 'column', md: 'row' }} spacing={2} alignItems={{ xs: 'stretch', md: 'center' }}>
          <Box flex={1}>
            <Stack direction="row" spacing={1.5} alignItems="center">
              <Box className="title-icon">
                <Warehouse />
              </Box>
              <Typography variant="h4">Akıllı Depo Yönetimi</Typography>
            </Stack>
          </Box>
          <TextField
            label="Şirket Adı"
            value={companyId}
            onChange={(event) => {
              setCompanyId(event.target.value);
              setPage(0);
            }}
            size="small"
          />
          <Tooltip title="Yenile">
            <span>
              <IconButton onClick={() => void loadData()} disabled={loading}>
                <Refresh />
              </IconButton>
            </span>
          </Tooltip>
        </Stack>
      </Paper>

      {error && <Alert severity="error" onClose={() => setError(null)}>{error}</Alert>}
      {message && <Alert severity="success" onClose={() => setMessage(null)}>{message}</Alert>}

      <Grid container spacing={2}>
        <SummaryCard title="Ürün" value={summary.productCount} icon={<Inventory2 />} />
        <SummaryCard title="Lokasyon" value={summary.locationCount} icon={<Warehouse />} />
        <SummaryCard title="Stok Satırı" value={summary.totalStockRows} icon={<MoveToInbox />} />
        <SummaryCard title="Minimum Altı" value={summary.lowStockCount} icon={<LocalShipping />} tone={summary.lowStockCount > 0 ? 'warning' : 'success'} />
      </Grid>

      <Paper className="toolbar" elevation={0}>
        <Stack direction={{ xs: 'column', lg: 'row' }} spacing={1.5} alignItems={{ xs: 'stretch', lg: 'center' }}>
          <TextField
            value={search}
            onChange={(event) => {
              setSearch(event.target.value);
              setPage(0);
            }}
            placeholder="Ürün, kod veya raf ara"
            size="small"
            InputProps={{
              startAdornment: (
                <InputAdornment position="start">
                  <Search />
                </InputAdornment>
              )
            }}
          />
          <FormControl size="small" sx={{ minWidth: 140 }}>
            <InputLabel>Birim</InputLabel>
            <Select
              value={unitFilter}
              label="Birim"
              onChange={(event) => {
                setUnitFilter(event.target.value);
                setPage(0);
              }}
            >
              <MenuItem value="">Tümü</MenuItem>
              {unitOptions.map((unit) => (
                <MenuItem key={unit} value={unit}>{unit}</MenuItem>
              ))}
            </Select>
          </FormControl>
          <Box flex={1} />
          <Button startIcon={<Add />} variant="outlined" onClick={() => {
            setProductForm(emptyProduct(companyId));
            setProductDialog(true);
          }}>Ürün</Button>
          <Button startIcon={<Add />} variant="outlined" onClick={() => {
            setLocationForm(emptyLocation(companyId));
            setLocationDialog(true);
          }}>Lokasyon</Button>
          <Button startIcon={<MoveToInbox />} variant="contained" onClick={() => openMove('entry')}>Giriş</Button>
          <Button startIcon={<Outbox />} color="secondary" variant="contained" onClick={() => openMove('exit')}>Çıkış</Button>
        </Stack>
      </Paper>

      <Grid container spacing={2}>
        <Grid item xs={12} lg={8.5}>
          <TableContainer component={Paper} className="data-panel">
            <Table size="small">
              <TableHead>
                <TableRow>
                  <TableCell>Ürün</TableCell>
                  <TableCell>Kategori</TableCell>
                  <TableCell>Lokasyon</TableCell>
                  <TableCell align="right">Miktar</TableCell>
                  <TableCell>Durum</TableCell>
                  <TableCell align="right">İşlem</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {stocks.map((stock) => (
                  <TableRow key={stock.id} hover>
                    <TableCell>
                      <Typography fontWeight={700}>{stock.productName}</Typography>
                      <Typography variant="caption" color="text.secondary">{stock.productCode}</Typography>
                    </TableCell>
                    <TableCell>{stock.category}</TableCell>
                    <TableCell>{stock.locationLabel}</TableCell>
                    <TableCell align="right">{stock.quantity} {stock.unit}</TableCell>
                    <TableCell>
                      <Chip
                        size="small"
                        color={stock.isBelowMinimum ? 'warning' : 'success'}
                        label={stock.isBelowMinimum ? 'Minimum altı' : 'Sağlıklı'}
                      />
                    </TableCell>
                    <TableCell align="right">
                      <Tooltip title="Stok girişi">
                        <IconButton onClick={() => openMove('entry', stock)}><MoveToInbox /></IconButton>
                      </Tooltip>
                      <Tooltip title="Stok çıkışı">
                        <IconButton onClick={() => openMove('exit', stock)}><Outbox /></IconButton>
                      </Tooltip>
                    </TableCell>
                  </TableRow>
                ))}
                {!stocks.length && (
                  <TableRow>
                    <TableCell colSpan={6}>
                      <Box className="empty-state">Kayıt bulunamadı.</Box>
                    </TableCell>
                  </TableRow>
                )}
              </TableBody>
            </Table>
            <TablePagination
              component="div"
              count={totalCount}
              page={page}
              rowsPerPage={pageSize}
              rowsPerPageOptions={[10, 25, 50, 100]}
              onPageChange={(_, nextPage) => setPage(nextPage)}
              onRowsPerPageChange={(event) => {
                setPageSize(Number(event.target.value));
                setPage(0);
              }}
            />
          </TableContainer>
        </Grid>
        <Grid item xs={12} lg={3.5}>
          <Paper className="side-panel" elevation={0}>
            <Typography variant="h6">Son Hareketler</Typography>
            <Stack spacing={1.2} mt={1.5}>
              {transactions.map((transaction) => (
                <Box key={transaction.id} className="activity-row">
                  <Chip
                    size="small"
                    color={transaction.transactionType === 'Giris' ? 'success' : 'secondary'}
                    label={transaction.transactionType === 'Giris' ? 'Giriş' : 'Çıkış'}
                  />
                  <Box>
                    <Typography fontWeight={700}>{transaction.productName}</Typography>
                    <Typography variant="caption" color="text.secondary">
                      {transaction.quantity} {transaction.unit} - {transaction.locationLabel}
                    </Typography>
                  </Box>
                </Box>
              ))}
              {!transactions.length && <Typography color="text.secondary">Henüz hareket yok.</Typography>}
            </Stack>
          </Paper>
        </Grid>
      </Grid>

      <ProductDialog
        open={productDialog}
        value={productForm}
        onChange={setProductForm}
        onClose={() => setProductDialog(false)}
        onSave={() => void saveProduct()}
      />
      <LocationDialog
        open={locationDialog}
        value={locationForm}
        onChange={setLocationForm}
        onClose={() => setLocationDialog(false)}
        onSave={() => void saveLocation()}
      />
      <MoveDialog
        open={moveDialog !== null}
        type={moveDialog ?? 'entry'}
        products={products}
        locations={locations}
        value={moveForm}
        quantityError={quantityError}
        onChange={setMoveForm}
        onClose={() => setMoveDialog(null)}
        onSave={() => void moveStock()}
      />
      <ConfirmDeleteDialog
        target={deleteTarget}
        onClose={() => setDeleteTarget(null)}
        onConfirm={() => void confirmDelete()}
      />

      <Paper className="manage-panel" elevation={0}>
        <ManageList
          title="Ürünler"
          rows={products.map((product) => ({
            id: product.id,
            label: `${product.productCode} - ${product.productName}`,
            meta: `${product.category} / ${product.unit}`,
            onEdit: () => {
              setProductForm(product);
              setProductDialog(true);
            },
            onDelete: () => setDeleteTarget({ type: 'product', id: product.id, label: product.productName })
          }))}
        />
        <ManageList
          title="Lokasyonlar"
          rows={locations.map((location) => ({
            id: location.id,
            label: `${location.zone}-${location.aisle}-${location.shelf}`,
            meta: `${location.capacity} ${location.capacityUnit} kapasite`,
            onEdit: () => {
              setLocationForm(location);
              setLocationDialog(true);
            },
            onDelete: () => setDeleteTarget({ type: 'location', id: location.id, label: `${location.zone}-${location.aisle}-${location.shelf}` })
          }))}
        />
      </Paper>
    </Box>
  );
}

function SummaryCard({ title, value, icon, tone = 'primary' }: { title: string; value: number; icon: React.ReactNode; tone?: 'primary' | 'success' | 'warning' }) {
  return (
    <Grid item xs={12} sm={6} lg={3}>
      <Card className={`summary-card ${tone}`}>
        <CardContent>
          <Box className="summary-icon">{icon}</Box>
          <Typography color="text.secondary">{title}</Typography>
          <Typography variant="h4">{value}</Typography>
        </CardContent>
      </Card>
    </Grid>
  );
}

function ProductDialog(props: {
  open: boolean;
  value: Partial<Product> & { companyId: string };
  onChange: (value: Partial<Product> & { companyId: string }) => void;
  onClose: () => void;
  onSave: () => void;
}) {
  const { open, value, onChange, onClose, onSave } = props;
  return (
    <Dialog open={open} onClose={onClose} fullWidth maxWidth="sm">
      <DialogTitle>{value.id ? 'Ürün Düzenle' : 'Ürün Ekle'}</DialogTitle>
      <DialogContent className="dialog-grid">
        <TextField label="Ürün Kodu" value={value.productCode ?? ''} onChange={(e) => onChange({ ...value, productCode: e.target.value })} />
        <TextField label="Ürün Adı" value={value.productName ?? ''} onChange={(e) => onChange({ ...value, productName: e.target.value })} />
        <TextField label="Kategori" value={value.category ?? ''} onChange={(e) => onChange({ ...value, category: e.target.value })} />
        <FormControl>
          <InputLabel>Birim</InputLabel>
          <Select label="Birim" value={value.unit ?? 'Adet'} onChange={(e) => onChange({ ...value, unit: e.target.value as Unit })}>
            {unitOptions.map((unit) => <MenuItem key={unit} value={unit}>{unit}</MenuItem>)}
          </Select>
        </FormControl>
        <TextField
          label="Minimum Stok"
          type="number"
          value={value.minimumStock ?? 0}
          inputProps={{ min: 0, step: integerOnlyUnits.includes((value.unit ?? 'Adet') as Unit) ? 1 : 0.001 }}
          onChange={(e) => onChange({ ...value, minimumStock: Number(e.target.value) })}
        />
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Vazgeç</Button>
        <Button variant="contained" onClick={onSave}>Kaydet</Button>
      </DialogActions>
    </Dialog>
  );
}

function LocationDialog(props: {
  open: boolean;
  value: Partial<Location> & { companyId: string };
  onChange: (value: Partial<Location> & { companyId: string }) => void;
  onClose: () => void;
  onSave: () => void;
}) {
  const { open, value, onChange, onClose, onSave } = props;
  return (
    <Dialog open={open} onClose={onClose} fullWidth maxWidth="sm">
      <DialogTitle>{value.id ? 'Lokasyon Düzenle' : 'Lokasyon Ekle'}</DialogTitle>
      <DialogContent className="dialog-grid">
        <TextField label="Bölge" value={value.zone ?? ''} onChange={(e) => onChange({ ...value, zone: e.target.value })} />
        <TextField label="Koridor" value={value.aisle ?? ''} onChange={(e) => onChange({ ...value, aisle: e.target.value })} />
        <TextField label="Raf" value={value.shelf ?? ''} onChange={(e) => onChange({ ...value, shelf: e.target.value })} />
        <TextField
          label="Kapasite"
          type="number"
          value={value.capacity ?? 1}
          inputProps={{ min: 1, step: integerOnlyUnits.includes((value.capacityUnit ?? 'Adet') as Unit) ? 1 : 0.001 }}
          onChange={(e) => onChange({ ...value, capacity: Number(e.target.value) })}
        />
        <FormControl>
          <InputLabel>Kapasite Birimi</InputLabel>
          <Select label="Kapasite Birimi" value={value.capacityUnit ?? 'Adet'} onChange={(e) => onChange({ ...value, capacityUnit: e.target.value as Unit })}>
            {unitOptions.map((unit) => <MenuItem key={unit} value={unit}>{unit}</MenuItem>)}
          </Select>
        </FormControl>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Vazgeç</Button>
        <Button variant="contained" onClick={onSave}>Kaydet</Button>
      </DialogActions>
    </Dialog>
  );
}

function MoveDialog(props: {
  open: boolean;
  type: 'entry' | 'exit';
  products: Product[];
  locations: Location[];
  value: { productId: number; warehouseLocationId: number; quantity: number; unit: Unit; note: string };
  quantityError: string;
  onChange: (value: { productId: number; warehouseLocationId: number; quantity: number; unit: Unit; note: string }) => void;
  onClose: () => void;
  onSave: () => void;
}) {
  const { open, type, products, locations, value, quantityError, onChange, onClose, onSave } = props;
  const selectedProduct = products.find((product) => product.id === value.productId);

  return (
    <Dialog open={open} onClose={onClose} fullWidth maxWidth="sm">
      <DialogTitle>{type === 'entry' ? 'Depoya Giriş' : 'Depodan Çıkış'}</DialogTitle>
      <DialogContent className="dialog-grid">
        <FormControl>
          <InputLabel>Ürün</InputLabel>
          <Select
            label="Ürün"
            value={value.productId}
            onChange={(e) => {
              const product = products.find((item) => item.id === Number(e.target.value));
              onChange({ ...value, productId: Number(e.target.value), unit: product?.unit ?? value.unit });
            }}
          >
            {products.map((product) => <MenuItem key={product.id} value={product.id}>{product.productName}</MenuItem>)}
          </Select>
        </FormControl>
        <FormControl>
          <InputLabel>Lokasyon</InputLabel>
          <Select label="Lokasyon" value={value.warehouseLocationId} onChange={(e) => onChange({ ...value, warehouseLocationId: Number(e.target.value) })}>
            {locations.map((location) => <MenuItem key={location.id} value={location.id}>{location.zone}-{location.aisle}-{location.shelf}</MenuItem>)}
          </Select>
        </FormControl>
        <TextField
          label="Adet / Miktar"
          type="number"
          value={value.quantity}
          error={Boolean(quantityError)}
          helperText={quantityError || `Seçili birim: ${selectedProduct?.unit ?? value.unit}`}
          inputProps={{ min: 1, step: integerOnlyUnits.includes(value.unit) ? 1 : 0.001 }}
          onChange={(e) => onChange({ ...value, quantity: Number(e.target.value) })}
        />
        <TextField label="Birim" value={value.unit} disabled />
        <TextField label="Not" value={value.note} onChange={(e) => onChange({ ...value, note: e.target.value })} multiline minRows={2} />
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Vazgeç</Button>
        <Button variant="contained" disabled={Boolean(quantityError) || !products.length || !locations.length} onClick={onSave}>
          Kaydet
        </Button>
      </DialogActions>
    </Dialog>
  );
}

function ConfirmDeleteDialog(props: {
  target: { type: 'product' | 'location'; id: number; label: string } | null;
  onClose: () => void;
  onConfirm: () => void;
}) {
  return (
    <Dialog open={Boolean(props.target)} onClose={props.onClose}>
      <DialogTitle>Silme Onayı</DialogTitle>
      <DialogContent>
        <Typography>{props.target?.label} kaydı soft delete ile silinecek.</Typography>
      </DialogContent>
      <DialogActions>
        <Button onClick={props.onClose}>Vazgeç</Button>
        <Button color="error" variant="contained" onClick={props.onConfirm}>Sil</Button>
      </DialogActions>
    </Dialog>
  );
}

function ManageList(props: {
  title: string;
  rows: { id: number; label: string; meta: string; onEdit: () => void; onDelete: () => void }[];
}) {
  return (
    <Box className="manage-list">
      <Typography variant="h6">{props.title}</Typography>
      <Stack spacing={1}>
        {props.rows.map((row) => (
          <Box key={row.id} className="manage-row">
            <Box flex={1}>
              <Typography fontWeight={700}>{row.label}</Typography>
              <Typography variant="caption" color="text.secondary">{row.meta}</Typography>
            </Box>
            <Tooltip title="Düzenle">
              <IconButton onClick={row.onEdit}><Edit /></IconButton>
            </Tooltip>
            <Tooltip title="Sil">
              <IconButton color="error" onClick={row.onDelete}><Delete /></IconButton>
            </Tooltip>
          </Box>
        ))}
        {!props.rows.length && <Typography color="text.secondary">Kayıt yok.</Typography>}
      </Stack>
    </Box>
  );
}

export default App;
