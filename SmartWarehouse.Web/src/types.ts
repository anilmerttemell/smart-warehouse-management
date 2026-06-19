export type Unit = 'Adet' | 'Kg' | 'Lt' | 'Koli' | 'Paket' | 'Metre';

export const unitOptions: Unit[] = ['Adet', 'Kg', 'Lt', 'Koli', 'Paket', 'Metre'];
export const integerOnlyUnits: Unit[] = ['Adet', 'Koli', 'Paket'];

export interface Product {
  id: number;
  companyId: string;
  productCode: string;
  productName: string;
  category: string;
  unit: Unit;
  minimumStock: number;
  createdAt: string;
}

export interface Location {
  id: number;
  companyId: string;
  zone: string;
  aisle: string;
  shelf: string;
  capacity: number;
  capacityUnit: Unit;
  createdAt: string;
}

export interface Stock {
  id: number;
  companyId: string;
  productId: number;
  productCode: string;
  productName: string;
  category: string;
  warehouseLocationId: number;
  locationLabel: string;
  quantity: number;
  unit: Unit;
  minimumStock: number;
  isBelowMinimum: boolean;
}

export interface Transaction {
  id: number;
  companyId: string;
  productId: number;
  productCode: string;
  productName: string;
  warehouseLocationId: number;
  locationLabel: string;
  quantity: number;
  unit: Unit;
  transactionType: 'Giris' | 'Cikis';
  note: string;
  createdAt: string;
}

export interface Summary {
  productCount: number;
  locationCount: number;
  totalStockRows: number;
  lowStockCount: number;
  totalQuantity: number;
}

export interface PagedResult<T> {
  success: boolean;
  data: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
