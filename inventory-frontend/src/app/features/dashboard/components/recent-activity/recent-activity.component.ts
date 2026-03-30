import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LucideAngularModule } from 'lucide-angular';

export interface Activity {
  id: string;
  product: string;
  type: string;
  quantity: number;
  timestamp: string;
  status: 'Completed' | 'Pending' | 'Error';
}

@Component({
  selector: 'app-recent-activity',
  standalone: true,
  imports: [CommonModule, LucideAngularModule],
  templateUrl: './recent-activity.component.html',
  styleUrl: './recent-activity.component.css'
})
export class RecentActivityComponent implements OnInit {
  activities = signal<Activity[]>([]);

  ngOnInit() {
    this.activities.set([
      { id: '1', product: 'Whole Milk 1L', type: 'Purchase', quantity: 12, timestamp: '12 mins ago', status: 'Completed' },
      { id: '2', product: 'Espresso Beans', type: 'Sale', quantity: -2, timestamp: '1 hour ago', status: 'Completed' },
      { id: '3', product: 'Caramel syrup', type: 'Waste', quantity: -1, timestamp: '3 hours ago', status: 'Error' },
      { id: '4', product: 'Oat Milk', type: 'Adjustment', quantity: 5, timestamp: '5 hours ago', status: 'Completed' },
      { id: '5', product: 'Takeaway Cups', type: 'Purchase', quantity: 500, timestamp: '1 day ago', status: 'Pending' }
    ]);
  }
}
