import axios from 'axios';
import { Location, PagedResult, Product, Stock, Summary, Transaction, Unit } from './types';

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? 'http://localhost:5045/api'
});

type ApiEnvelope<T> = {
  Success: boolean;
  Message?: string;
  Data: T;
  ErrorCode?: string;
};

const camelize = <T>(value: unknown): T => {
  if (Array.isArray(value)) {
    return value.map((item) => camelize(item)) as T;
  }

  if (value && typeof value === 'object') {
    return Object.fromEntries(
      Object.entries(value).map(([key, val]) => [
        key.charAt(0).toLowerCase() + key.slice(1),
        camelize(val)
      ])
    ) as T;
  }

  return value as T;
};

const unwrap = <T>(data: ApiEnvelope<unknown>): T => camelize<T>(data.Data);

export const warehouseApi = {
  async getSummary(companyId: string) {
    const response = await api.get<ApiEnvelope<unknown>>('/inventory/summary', { params: { companyId } });
    return unwrap<Summary>(response.data);
  },
  async getStocks(companyId: string, page: number, pageSize: number, search: string, unit: string) {
    const response = await api.get<ApiEnvelope<unknown>>('/inventory/stocks', {
      params: { companyId, page, pageSize, search, unit: unit || undefined }
    });
    return unwrap<PagedResult<Stock>>(response.data);
  },
  async getProducts(companyId: string) {
    const response = await api.get<ApiEnvelope<unknown>>(`/products/by-company/${companyId}`);
    return unwrap<Product[]>(response.data);
  },
  async getLocations(companyId: string) {
    const response = await api.get<ApiEnvelope<unknown>>(`/locations/by-company/${companyId}`);
    return unwrap<Location[]>(response.data);
  },
  async getTransactions(companyId: string) {
    const response = await api.get<ApiEnvelope<unknown>>('/inventory/transactions/recent', { params: { companyId } });
    return unwrap<Transaction[]>(response.data);
  },
  async saveProduct(product: Partial<Product> & { companyId: string }) {
    const payload = {
      Id: product.id ?? 0,
      CompanyId: product.companyId,
      ProductCode: product.productCode,
      ProductName: product.productName,
      Category: product.category,
      Unit: product.unit,
      MinimumStock: Number(product.minimumStock)
    };
    const url = product.id ? '/products/update' : '/products/create';
    const response = await api.post<ApiEnvelope<unknown>>(url, payload);
    return unwrap<Product>(response.data);
  },
  async deleteProduct(id: number, companyId: string) {
    await api.post('/products/delete', { Id: id, CompanyId: companyId });
  },
  async saveLocation(location: Partial<Location> & { companyId: string }) {
    const payload = {
      Id: location.id ?? 0,
      CompanyId: location.companyId,
      Zone: location.zone,
      Aisle: location.aisle,
      Shelf: location.shelf,
      Capacity: Number(location.capacity),
      CapacityUnit: location.capacityUnit
    };
    const url = location.id ? '/locations/update' : '/locations/create';
    const response = await api.post<ApiEnvelope<unknown>>(url, payload);
    return unwrap<Location>(response.data);
  },
  async deleteLocation(id: number, companyId: string) {
    await api.post('/locations/delete', { Id: id, CompanyId: companyId });
  },
  async moveStock(params: {
    companyId: string;
    productId: number;
    warehouseLocationId: number;
    quantity: number;
    unit: Unit;
    note: string;
    type: 'entry' | 'exit';
  }) {
    const response = await api.post<ApiEnvelope<unknown>>(`/inventory/${params.type}`, {
      CompanyId: params.companyId,
      ProductId: params.productId,
      WarehouseLocationId: params.warehouseLocationId,
      Quantity: params.quantity,
      Unit: params.unit,
      Note: params.note
    });
    return unwrap<Stock>(response.data);
  }
};
