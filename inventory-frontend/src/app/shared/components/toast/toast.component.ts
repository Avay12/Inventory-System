import { Component, Input, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LucideAngularModule } from 'lucide-angular';

export interface Toast {
  id: string;
  message: string;
  type: 'success' | 'error' | 'warning';
}

@Component({
  selector: 'app-toast',
  standalone: true,
  imports: [CommonModule, LucideAngularModule],
  styleUrl: './toast.component.css'
})
export class ToastComponent {
  toasts = signal<Toast[]>([]);

  show(message: string, type: 'success' | 'error' | 'warning' = 'success') {
    const id = Math.random().toString(36).substring(2);
    this.toasts.set([...this.toasts(), { id, message, type }]);
    setTimeout(() => {
       this.toasts.set(this.toasts().filter(t => t.id !== id));
    }, 3000);
  }
}
