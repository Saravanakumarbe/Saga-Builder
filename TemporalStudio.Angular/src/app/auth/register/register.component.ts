import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../shared/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, MatCardModule, MatButtonModule, MatInputModule, MatFormFieldModule, RouterLink],
  template: `
    <div class="min-h-screen flex items-center justify-center bg-gradient-to-br from-violet-600 to-slate-900 p-4">
      <mat-card class="w-full max-w-md p-4">
        <h2 class="text-2xl font-semibold mb-2">Create account</h2>
        <p class="text-sm text-gray-500 mb-4">Start building workflows with Temporal Studio</p>
        <div class="flex flex-col gap-3">
          <mat-form-field appearance="outline">
            <mat-label>Name</mat-label>
            <input matInput [(ngModel)]="name" />
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Email</mat-label>
            <input matInput [(ngModel)]="email" type="email" />
          </mat-form-field>
          <mat-form-field appearance="outline">
            <mat-label>Password</mat-label>
            <input matInput [(ngModel)]="password" type="password" />
          </mat-form-field>
          <button mat-flat-button color="primary" (click)="submit()">Register</button>
          <a routerLink="/login" class="text-sm">Already have an account?</a>
        </div>
      </mat-card>
    </div>
  `
})
export class RegisterComponent {
  name = '';
  email = '';
  password = '';

  constructor(private authService: AuthService) {}

  submit() {
    this.authService.register(this.name, this.email, this.password);
  }
}
