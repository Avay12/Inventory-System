import { Component, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LucideAngularModule } from 'lucide-angular';

interface Metric {
  label: string;
  value: string;
  status: 'healthy' | 'issue' | 'critical';
  icon: string;
}

@Component({
  selector: 'app-system-monitor',
  standalone: true,
  imports: [CommonModule, LucideAngularModule],
  templateUrl: './system-monitor.component.html',
  styleUrl: './system-monitor.component.css'
})
export class SystemMonitorComponent implements OnInit {
  metrics = signal<Metric[]>([]);

  ngOnInit() {
    this.metrics.set([
      { label: 'API Uptime', value: '99.98%', status: 'healthy', icon: 'zap' },
      { label: 'DB Latency', value: '14ms', status: 'healthy', icon: 'database' },
      { label: 'SSO Health', value: 'Degraded', status: 'issue', icon: 'shield' },
      { label: 'Memory Usage', value: '42%', status: 'healthy', icon: 'cpu' },
    ]);
  }
}
