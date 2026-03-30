import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProductStore, Product } from '../../../../core/services/product.store';
import { LucideAngularModule } from 'lucide-angular';
import { ProductModalComponent } from '../../../../shared/components/product-modal/product-modal.component';
import { TransactionFormComponent } from '../../../../shared/components/transaction-form/transaction-form.component';
import { ToastComponent } from '../../../../shared/components/toast/toast.component';
import { LoadingSpinnerComponent } from '../../../../shared/components/loading-spinner/loading-spinner.component';
import { RecentActivityComponent } from '../../components/recent-activity/recent-activity.component';
import { StockTrendComponent } from '../../components/stock-trend/stock-trend.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  providers: [ProductStore],
  imports: [
    CommonModule, 
    LucideAngularModule, 
    ProductModalComponent, 
    TransactionFormComponent, 
    ToastComponent, 
    LoadingSpinnerComponent,
    RecentActivityComponent,
    StockTrendComponent
  ],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {
  readonly store = inject(ProductStore);
  
  isProductModalOpen = signal(false);
  isTransactionModalOpen = signal(false);
  editingProduct = signal<Product | null>(null);

  ngOnInit() {
    this.store.loadMockData();
  }

  openEditModal(product: Product) {
    this.editingProduct.set(product);
    this.isProductModalOpen.set(true);
  }

  closeModals() {
    this.isProductModalOpen.set(false);
    this.isTransactionModalOpen.set(false);
    this.editingProduct.set(null);
  }

  onProductSubmit(product: Partial<Product>) {
    console.log('Product submitted:', product);
    this.closeModals();
    // In real app: this.store.addProduct/updateProduct(product)
  }

  onTransactionSubmit(transaction: any) {
    console.log('Transaction submitted:', transaction);
    this.closeModals();
  }
}
