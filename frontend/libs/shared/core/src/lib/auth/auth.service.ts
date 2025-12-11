import { Injectable, inject, InjectionToken } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import {
    LoginRequest,
    LoginResponse,
    RegisterRequest,
    RegisterResponse,
    RefreshTokenResponse
} from '@frontend/shared/models';
import { AuthStateService } from './auth-state.service';

export const AUTH_API_URL = new InjectionToken<string>('AUTH_API_URL');

@Injectable({
    providedIn: 'root'
})
export class AuthService {
    private readonly http = inject(HttpClient);
    private readonly authState = inject(AuthStateService);
    private readonly apiUrl = inject(AUTH_API_URL, { optional: true }) ?? '/api/auth';

    login(request: LoginRequest): Observable<LoginResponse> {
        return this.http.post<LoginResponse>(`${this.apiUrl}/login`, request).pipe(
            tap(response => {
                const user = {
                    id: response.userId,
                    email: response.email,
                    firstName: response.firstName,
                    lastName: response.lastName,
                    isActive: true,
                    createdAt: new Date()
                };
                this.authState.setAuth(user, response.accessToken, response.refreshToken);
            })
        );
    }

    register(request: RegisterRequest): Observable<RegisterResponse> {
        return this.http.post<RegisterResponse>(`${this.apiUrl}/register`, request);
    }

    forgotPassword(email: string): Observable<{ message: string }> {
        return this.http.post<{ message: string }>(`${this.apiUrl}/forgot-password`, { email });
    }

    resetPassword(token: string, newPassword: string): Observable<{ message: string }> {
        return this.http.post<{ message: string }>(`${this.apiUrl}/reset-password`, { token, newPassword });
    }

    refreshToken(): Observable<RefreshTokenResponse> {
        const refreshToken = this.authState.refreshToken();
        if (!refreshToken) {
            throw new Error('No refresh token available');
        }

        return this.http.post<RefreshTokenResponse>(`${this.apiUrl}/refresh-token`, { refreshToken }).pipe(
            tap(response => {
                this.authState.updateTokens(response.accessToken, response.refreshToken);
            })
        );
    }

    logout(): void {
        this.authState.clearAuth();
    }

    isAuthenticated(): boolean {
        return this.authState.isAuthenticated();
    }
}
