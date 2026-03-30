import { Component, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LucideAngularModule } from 'lucide-angular';

interface AuditEntry {
  id: string;
  user: string;
  action: string;
  target: string;
  timestamp: Date;
  status: 'success' | 'warning' | 'error';
}

@Component({
  selector: 'app-audit-log',
  standalone: true,
  imports: [CommonModule, LucideAngularModule],
  templateUrl: './audit-log.component.html',
  styleUrl: './audit-log.component.css'
})
export class AuditLogComponent implements OnInit {
  logs = signal<AuditEntry[]>([]);

  ngOnInit() {
    this.logs.set([
      { id: '1', user: 'Admin', action: 'Stock Update', target: 'Arabica Coffee', timestamp: new Date(), status: 'success' },
      { id: '2', user: 'System', action: 'Auth Sync', target: 'Azure SSO', timestamp: new Date(), status: 'success' },
      { id: '3', user: 'Manager', action: 'Threshold Change', target: 'Whole Milk', timestamp: new Date(), status: 'warning' },
    ]);
  }
}
