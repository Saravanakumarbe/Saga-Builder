import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, MatCardModule, MatButtonModule, MatIconModule],
  template: `
    <div class="grid gap-4 md:grid-cols-3">
      <mat-card class="p-4">
        <div class="flex items-center justify-between">
          <div>
            <p class="text-sm text-gray-500">Workflows</p>
            <h3 class="text-3xl font-semibold">24</h3>
          </div>
          <mat-icon color="primary">account_tree</mat-icon>
        </div>
      </mat-card>
      <mat-card class="p-4">
        <div class="flex items-center justify-between">
          <div>
            <p class="text-sm text-gray-500">Executions</p>
            <h3 class="text-3xl font-semibold">128</h3>
          </div>
          <mat-icon color="accent">play_circle</mat-icon>
        </div>
      </mat-card>
      <mat-card class="p-4">
        <div class="flex items-center justify-between">
          <div>
            <p class="text-sm text-gray-500">Alerts</p>
            <h3 class="text-3xl font-semibold">3</h3>
          </div>
          <mat-icon color="warn">warning</mat-icon>
        </div>
      </mat-card>
    </div>
  `
})
export class DashboardComponent {}
