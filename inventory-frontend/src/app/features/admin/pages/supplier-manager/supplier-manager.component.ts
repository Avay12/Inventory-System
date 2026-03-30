import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LucideAngularModule } from 'lucide-angular';

export interface Supplier {
  id: string;
  name: string;
  email: string;
  phone: string;
  address: string;
  contactPerson: string;
}

@Component({
  selector: 'app-supplier-manager',
  standalone: true,
  imports: [CommonModule, LucideAngularModule],
  templateUrl: './supplier-manager.component.html',
  styleUrl: './supplier-manager.component.css'
})
export class SupplierManagerComponent implements OnInit {
  suppliers = signal<Supplier[]>([]);
  isLoading = signal(false);

  ngOnInit() {
    this.loadSuppliers();
  }

  loadSuppliers() {
    this.isLoading.set(true);
    // Mocking for smooth UI demonstration
    setTimeout(() => {
      this.suppliers.set([
        { id: '1', name: 'Gourmet Roasters', email: 'orders@gourmet.io', phone: '+1 555-0101', address: '123 Coffee lane', contactPerson: 'John Bean' },
        { id: '2', name: 'Dairy Fresh Co.', email: 'logistics@dairyfresh.com', phone: '+1 555-0202', address: '456 Milk road', contactPerson: 'Jane Doe' },
        { id: '3', name: 'Global Packaging', email: 'sales@globalpack.net', phone: '+1 555-0303', address: '789 Box st', contactPerson: 'Bob Builder' }
      ]);
      this.isLoading.set(false);
    }, 1000);
  }
}
