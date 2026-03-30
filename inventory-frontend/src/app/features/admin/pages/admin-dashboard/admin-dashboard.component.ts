import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LucideAngularModule } from 'lucide-angular';
import { RouterLink } from '@angular/router';
import { ProductStore } from '../../../../core/services/product.store';

import { AuditLogComponent } from '../../components/audit-log/audit-log.component';
import { SystemMonitorComponent } from '../../components/system-monitor/system-monitor.component';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  providers: [ProductStore],
  imports: [
    CommonModule, 
    LucideAngularModule, 
    RouterLink,
    AuditLogComponent,
    SystemMonitorComponent
  ],
  templateUrl: './admin-dashboard.component.html',
  styleUrl: './admin-dashboard.component.css'
})
export class AdminDashboardComponent {
  suppliers = [
    { name: 'Gourmet Roasters', email: 'orders@gourmet.io' },
    { name: 'Dairy Fresh Co.', email: 'logistics@dairyfresh.com' },
    { name: 'Global Packaging', email: 'sales@globalpack.net' },
  ];

  recipes = [
    { name: 'Caramel Macchiato (Large)', ingredients: 5 },
    { name: 'Artisan Sourdough Toast', ingredients: 3 },
    { name: 'Double Espresso Shot', ingredients: 2 },
  ];
}
