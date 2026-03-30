import { signalStore, withState, withMethods, patchState, withComputed } from '@ngrx/signals';
import { computed, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { pipe, switchMap, tap, catchError, of } from 'rxjs';

export interface Product {
  id: string;
  name: string;
  sku: string;
  price: number;
  currentStockCount: number;
  lowStockThreshold: number;
  categoryId: string;
}

interface ProductState {
  products: Product[];
  isLoading: boolean;
  error: string | null;
}

const initialState: ProductState = {
  products: [],
  isLoading: false,
  error: null,
};

export const ProductStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withComputed(({ products }) => ({
    lowStockCount: computed(() => products().filter(p => p.currentStockCount <= p.lowStockThreshold).length),
    totalInventoryValue: computed(() => products().reduce((acc, p) => acc + (p.price * p.currentStockCount), 0)),
  })),
  withMethods((store, http = inject(HttpClient)) => ({
    loadProducts: rxMethod<void>(
      pipe(
        tap(() => patchState(store, { isLoading: true })),
        switchMap(() => 
          http.get<Product[]>('/api/products').pipe(
            tap((products) => patchState(store, { products, isLoading: false })),
            catchError((err) => {
              patchState(store, { error: (err as Error).message, isLoading: false });
              return of([]);
            })
          )
        )
      )
    ),
    addProduct: rxMethod<Partial<Product>>(
        pipe(
            tap(() => patchState(store, { isLoading: true })),
            switchMap((product) => 
                http.post<Product>('/api/products', product).pipe(
                    tap((newProduct) => patchState(store, { 
                        products: [...store.products(), newProduct],
                        isLoading: false 
                    })),
                    catchError((err) => {
                        patchState(store, { error: (err as Error).message, isLoading: false });
                        return of(null);
                    })
                )
            )
        )
    ),
    updateProduct: rxMethod<Product>(
        pipe(
            tap(() => patchState(store, { isLoading: true })),
            switchMap((product) => 
                http.put<void>(`/api/products/${product.id}`, product).pipe(
                    tap(() => patchState(store, { 
                        products: store.products().map(p => p.id === product.id ? product : p),
                        isLoading: false 
                    })),
                    catchError((err) => {
                        patchState(store, { error: (err as Error).message, isLoading: false });
                        return of(null);
                    })
                )
            )
        )
    ),
    loadMockData() {
       const mockProducts: Product[] = [
         { id: '1', name: 'Coffee Beans (Arabica)', sku: 'COF-ARA-01', price: 25.0, currentStockCount: 45, lowStockThreshold: 10, categoryId: '1' },
         { id: '2', name: 'Whole Milk', sku: 'MLK-WHL-01', price: 3.5, currentStockCount: 5, lowStockThreshold: 20, categoryId: '1' },
         { id: '3', name: 'Caramel Syrup', sku: 'SYR-CAR-05', price: 12.0, currentStockCount: 2, lowStockThreshold: 5, categoryId: '1' },
         { id: '4', name: 'Paper Cups (12oz)', sku: 'CUP-12OZ-100', price: 0.15, currentStockCount: 1200, lowStockThreshold: 500, categoryId: '1' },
       ];
       patchState(store, { products: mockProducts });
    }
  }))
);
