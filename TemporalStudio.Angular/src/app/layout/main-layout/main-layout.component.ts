import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterOutlet } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { AuthService } from '../../shared/services/auth.service';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, MatToolbarModule, MatSidenavModule, MatListModule, MatButtonModule, MatIconModule, MatSlideToggleModule],
  template: `
    <mat-sidenav-container class="h-screen">
      <mat-sidenav #sidenav mode="side" opened class="w-64">
        <div class="p-4 border-b">
          <h2 class="text-xl font-semibold">Temporal Studio</h2>
          <p class="text-sm text-gray-500">Operations Console</p>
        </div>
        <mat-nav-list>
          <a mat-list-item routerLink="/dashboard"><mat-icon matListItemIcon>dashboard</mat-icon><span>Dashboard</span></a>
          <a mat-list-item routerLink="/dashboard"><mat-icon matListItemIcon>timeline</mat-icon><span>Workflows</span></a>
          <a mat-list-item routerLink="/dashboard"><mat-icon matListItemIcon>play_arrow</mat-icon><span>Executions</span></a>
        </mat-nav-list>
      </mat-sidenav>

      <mat-sidenav-content>
        <mat-toolbar color="primary" class="flex justify-between">
          <button mat-icon-button (click)="sidenav.toggle()"><mat-icon>menu</mat-icon></button>
          <span>Temporal Studio</span>
          <div class="flex items-center gap-2">
            <mat-slide-toggle [checked]="darkMode" (change)="toggleTheme($event.checked)">Dark</mat-slide-toggle>
            <button mat-icon-button (click)="logout()"><mat-icon>logout</mat-icon></button>
          </div>
        </mat-toolbar>
        <main class="p-4">
          <router-outlet></router-outlet>
        </main>
      </mat-sidenav-content>
    </mat-sidenav-container>
  `
})
export class MainLayoutComponent {
  darkMode = false;

  constructor(private authService: AuthService) {}

  toggleTheme(enabled: boolean): void {
    this.darkMode = enabled;
    document.body.classList.toggle('dark-theme', enabled);
  }

  logout(): void {
    this.authService.logout();
  }
}
