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
  selector: 'app-forgot-password',
  standalone: true,
  imports: [CommonModule, FormsModule, MatCardModule, MatButtonModule, MatInputModule, MatFormFieldModule, RouterLink],
  template: `
    <div class="min-h-screen flex items-center justify-center bg-gradient-to-br from-cyan-600 to-slate-900 p-4">
      <mat-card class="w-full max-w-md p-4">
        <h2 class="text-2xl font-semibold mb-2">Reset password</h2>
        <p class="text-sm text-gray-500 mb-4">We will send recovery instructions</p>
        <mat-form-field appearance="outline" class="w-full">
          <mat-label>Email</mat-label>
          <input matInput [(ngModel)]="email" type="email" />
        </mat-form-field>
        <button mat-flat-button color="primary" (click)="submit()">Send reset link</button>
        <a routerLink="/login" class="text-sm mt-3 block">Back to login</a>
      </mat-card>
    </div>
  `
})
export class ForgotPasswordComponent {
  email = '';

  constructor(private authService: AuthService) {}

  submit() {
    this.authService.forgotPassword(this.email);
  }
}
