import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LucideAngularModule } from 'lucide-angular';

@Component({
  selector: 'app-landing-features',
  standalone: true,
  imports: [CommonModule, LucideAngularModule],
  templateUrl: './landing-features.component.html',
  styleUrl: './landing-features.component.css'
})
export class LandingFeaturesComponent {}
