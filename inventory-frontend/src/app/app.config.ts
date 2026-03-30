import { ApplicationConfig, importProvidersFrom } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { provideHttpClient, withFetch, withInterceptors } from '@angular/common/http';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { LucideAngularModule, 
  Package, LayoutDashboard, Settings, ShoppingCart, LogOut, Menu, User,
  ShieldCheck, Gauge, Zap, Layers, ArrowRight, AlertTriangle, TrendingUp,
  DollarSign, Activity, ArrowUpRight, ArrowDownRight, Users, Truck,
  Receipt, Database, Plus, Search, Filter, MoreHorizontal, ChefHat
} from 'lucide-angular';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    provideAnimationsAsync(),
    provideHttpClient(
      withFetch(),
      withInterceptors([authInterceptor])
    ),
    importProvidersFrom(LucideAngularModule.pick({
      Package, LayoutDashboard, Settings, ShoppingCart, LogOut, Menu, User,
      ShieldCheck, Gauge, Zap, Layers, ArrowRight, AlertTriangle, TrendingUp,
      DollarSign, Activity, ArrowUpRight, ArrowDownRight, Users, Truck,
      Receipt, Database, Plus, Search, Filter, MoreHorizontal, ChefHat
    }))
  ]
};
