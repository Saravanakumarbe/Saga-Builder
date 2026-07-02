import { Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { UserModel } from '../models/user.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly storageKey = 'temporal-studio-user';
  currentUser = signal<UserModel | null>(this.readUser());

  constructor(private router: Router) {}

  login(email: string, password: string): boolean {
    if (!email || !password) return false;
    const user: UserModel = {
      id: crypto.randomUUID(),
      email,
      name: email.split('@')[0],
      token: 'demo-jwt-token'
    };
    localStorage.setItem(this.storageKey, JSON.stringify(user));
    this.currentUser.set(user);
    this.router.navigate(['/dashboard']);
    return true;
  }

  register(name: string, email: string, password: string): boolean {
    if (!name || !email || !password) return false;
    const user: UserModel = {
      id: crypto.randomUUID(),
      email,
      name,
      token: 'demo-jwt-token'
    };
    localStorage.setItem(this.storageKey, JSON.stringify(user));
    this.currentUser.set(user);
    this.router.navigate(['/dashboard']);
    return true;
  }

  forgotPassword(email: string): boolean {
    return !!email;
  }

  logout(): void {
    localStorage.removeItem(this.storageKey);
    this.currentUser.set(null);
    this.router.navigate(['/login']);
  }

  private readUser(): UserModel | null {
    const raw = localStorage.getItem(this.storageKey);
    return raw ? JSON.parse(raw) as UserModel : null;
  }
}
