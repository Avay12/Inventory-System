import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LucideAngularModule } from 'lucide-angular';

@Component({
  selector: 'app-stock-trend',
  standalone: true,
  imports: [CommonModule, LucideAngularModule],
  templateUrl: './stock-trend.component.html',
  styleUrl: './stock-trend.component.css'
})
export class StockTrendComponent implements OnInit {
  trendData = signal<number[]>([10, 25, 15, 30, 45, 35, 60, 50, 80]);
  points = signal<string>('');

  ngOnInit() {
    this.generatePoints();
  }

  generatePoints() {
    const data = this.trendData();
    const width = 200;
    const height = 60;
    const max = Math.max(...data);
    const min = Math.min(...data);
    const range = max - min;

    const pts = data.map((val, i) => {
      const x = (i / (data.length - 1)) * width;
      const y = height - ((val - min) / range) * height;
      return `${x},${y}`;
    }).join(' ');

    this.points.set(pts);
  }
}
