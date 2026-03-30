import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LucideAngularModule } from 'lucide-angular';
import { FormsModule } from '@angular/forms';

export interface Ingredient {
  id: string;
  name: string;
  quantity: number;
  unit: string;
}

export interface Recipe {
  id: string;
  name: string;
  description: string;
  ingredients: Ingredient[];
}

@Component({
  selector: 'app-recipe-builder',
  standalone: true,
  imports: [CommonModule, LucideAngularModule, FormsModule],
  templateUrl: './recipe-builder.component.html',
  styleUrl: './recipe-builder.component.css'
})
export class RecipeBuilderComponent implements OnInit {
  recipes = signal<Recipe[]>([]);
  selectedRecipe = signal<Recipe | null>(null);
  isEditing = signal(false);

  ngOnInit() {
    this.loadRecipes();
  }

  loadRecipes() {
    // Mocking for high-density enterprise UI
    this.recipes.set([
      { id: '1', name: 'Caramel Macchiato (Large)', description: 'Standard recipe for Large 16oz', ingredients: [
        { id: 'i1', name: 'Whole Milk', quantity: 300, unit: 'ml' },
        { id: 'i2', name: 'Espresso Beans', quantity: 21, unit: 'g' },
        { id: 'i3', name: 'Caramel Syrup', quantity: 30, unit: 'ml' },
        { id: 'i4', name: 'Vanilla Syrup', quantity: 15, unit: 'ml' }
      ]},
      { id: '2', name: 'Artisan Sourdough Toast', description: 'Double slice breakfast prep', ingredients: [
        { id: 'i5', name: 'Sourdough Loaf', quantity: 0.1, unit: 'units' },
        { id: 'i6', name: 'Butter Portions', quantity: 1, unit: 'units' },
        { id: 'i7', name: 'Sea Salt', quantity: 1, unit: 'g' }
      ]}
    ]);
    this.selectedRecipe.set(this.recipes()[0]);
  }

  select(recipe: Recipe) {
    this.selectedRecipe.set(recipe);
    this.isEditing.set(false);
  }

  addIngredient() {
    if (this.selectedRecipe()) {
       this.selectedRecipe()?.ingredients.push({ id: Math.random().toString(), name: 'New Ingredient', quantity: 0, unit: 'units' });
    }
  }

  removeIngredient(index: number) {
    this.selectedRecipe()?.ingredients.splice(index, 1);
  }
}
