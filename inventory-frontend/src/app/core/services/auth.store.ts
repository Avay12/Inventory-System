import { signalStore, withState, withMethods, patchState, withComputed } from '@ngrx/signals';
import { computed, inject } from '@angular/core';
import { Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { rxMethod } from '@ngrx/signals/rxjs-interop';
import { pipe, switchMap, tap, catchError, of } from 'rxjs';

export interface User {
  id: string;
  email: string;
  name: string;
  role: string;
}

interface AuthState {
  user: User | null;
  token: string | null;
  isLoading: boolean;
  error: string | null;
}

const initialState: AuthState = {
  user: null,
  token: localStorage.getItem('token'),
  isLoading: false,
  error: null,
};

export const AuthStore = signalStore(
  { providedIn: 'root' },
  withState(initialState),
  withComputed(({ user }) => ({
    isAuthenticated: computed(() => !!user()),
    isAdmin: computed(() => user()?.role === 'Admin'),
  })),
  withMethods((store, http = inject(HttpClient), router = inject(Router)) => ({
    login: rxMethod<{ email: string; password: string }>(
      pipe(
        tap(() => patchState(store, { isLoading: true, error: null })),
        switchMap((credentials) => 
          http.post<{ token: string; user: User }>('/api/auth/login', credentials).pipe(
            tap(({ token, user }) => {
              localStorage.setItem('token', token);
              patchState(store, { token, user, isLoading: false });
              router.navigate(['/dashboard']);
            }),
            catchError((err) => {
              patchState(store, { error: 'Invalid credentials', isLoading: false });
              return of(null);
            })
          )
        )
      )
    ),
    logout() {
      localStorage.removeItem('token');
      patchState(store, { user: null, token: null });
      router.navigate(['/']);
    },
    // Mock login for demo
    mockLogin(email: string) {
       const mockUser: User = { id: '1', email, name: 'Senior Developer', role: 'Admin' };
       const mockToken = 'mock-jwt-token';
       localStorage.setItem('token', mockToken);
       patchState(store, { user: mockUser, token: mockToken });
       router.navigate(['/dashboard']);
    }
  }))
);
