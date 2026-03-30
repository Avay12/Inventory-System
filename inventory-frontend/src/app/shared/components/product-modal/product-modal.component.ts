import { Component, EventEmitter, Input, Output, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LucideAngularModule } from 'lucide-angular';
import { Product } from '../../../core/services/product.store';

@Component({
  selector: 'app-product-modal',
  standalone: true,
  imports: [CommonModule, FormsModule, LucideAngularModule],
  styleUrl: './product-modal.component.css'
})
export class ProductModalComponent {
  @Input() product: Product | null = null;
  @Output() close = new EventEmitter<void>();
  @Output() submit = new EventEmitter<Partial<Product>>();

  formData: Partial<Product> = {
    name: '',
    sku: '',
    price: 0,
    currentStockCount: 0,
    lowStockThreshold: 0
  };

  ngOnInit() {
    if (this.product) {
      this.formData = { ...this.product };
    }
  }
}
