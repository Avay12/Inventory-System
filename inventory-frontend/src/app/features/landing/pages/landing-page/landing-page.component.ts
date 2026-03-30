import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { LucideAngularModule } from 'lucide-angular';
import { LandingNavComponent } from '../../components/landing-nav/landing-nav.component';
import { LandingHeroComponent } from '../../components/landing-hero/landing-hero.component';
import { LandingFeaturesComponent } from '../../components/landing-features/landing-features.component';
import { LandingFooterComponent } from '../../components/landing-footer/landing-footer.component';

@Component({
  selector: 'app-landing-page',
  standalone: true,
  imports: [
    CommonModule, 
    RouterLink, 
    LucideAngularModule,
    LandingNavComponent,
    LandingHeroComponent,
    LandingFeaturesComponent,
    LandingFooterComponent
  ],
  templateUrl: './landing-page.component.html',
  styleUrl: './landing-page.component.css'
})
export class LandingPageComponent {}
