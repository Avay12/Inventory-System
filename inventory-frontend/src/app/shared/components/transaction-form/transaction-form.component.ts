import { Component, EventEmitter, Input, Output, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LucideAngularModule } from 'lucide-angular';
import { Product } from '../../../core/services/product.store';

@Component({
  selector: 'app-transaction-form',
  standalone: true,
  imports: [CommonModule, FormsModule, LucideAngularModule],
  styleUrl: './transaction-form.component.css'
})
export class TransactionFormComponent {
  @Input() products: Product[] = [];
  @Output() close = new EventEmitter<void>();
  @Output() submit = new EventEmitter<any>();

  formData = {
    productId: '',
    type: 5, // Default to Sale
    quantity: 1,
    notes: ''
  };

  ngOnInit() {
    if (this.products.length > 0) {
      this.formData.productId = this.products[0].id;
    }
  }
}
