import { Injectable, signal, computed } from '@angular/core';
import { User } from '@frontend/shared/models';

export interface AuthState {
    user: User | null;
    accessToken: string | null;
    refreshToken: string | null;
    isAuthenticated: boolean;
}

@Injectable({
    providedIn: 'root'
})
export class AuthStateService {
    private readonly TOKEN_KEY = 'access_token';
    private readonly REFRESH_TOKEN_KEY = 'refresh_token';
    private readonly USER_KEY = 'user';

    // Signals
    private userSignal = signal<User | null>(this.loadUser());
    private accessTokenSignal = signal<string | null>(this.loadToken());
    private refreshTokenSignal = signal<string | null>(this.loadRefreshToken());

    // Computed signals
    readonly user = this.userSignal.asReadonly();
    readonly accessToken = this.accessTokenSignal.asReadonly();
    readonly refreshToken = this.refreshTokenSignal.asReadonly();
    readonly isAuthenticated = computed(() => !!this.accessTokenSignal() && !!this.userSignal());

    setAuth(user: User, accessToken: string, refreshToken: string): void {
        this.userSignal.set(user);
        this.accessTokenSignal.set(accessToken);
        this.refreshTokenSignal.set(refreshToken);

        localStorage.setItem(this.USER_KEY, JSON.stringify(user));
        localStorage.setItem(this.TOKEN_KEY, accessToken);
        localStorage.setItem(this.REFRESH_TOKEN_KEY, refreshToken);
    }

    updateTokens(accessToken: string, refreshToken: string): void {
        this.accessTokenSignal.set(accessToken);
        this.refreshTokenSignal.set(refreshToken);

        localStorage.setItem(this.TOKEN_KEY, accessToken);
        localStorage.setItem(this.REFRESH_TOKEN_KEY, refreshToken);
    }

    clearAuth(): void {
        this.userSignal.set(null);
        this.accessTokenSignal.set(null);
        this.refreshTokenSignal.set(null);

        localStorage.removeItem(this.USER_KEY);
        localStorage.removeItem(this.TOKEN_KEY);
        localStorage.removeItem(this.REFRESH_TOKEN_KEY);
    }

    private loadUser(): User | null {
        if (typeof localStorage === 'undefined') return null;
        const userJson = localStorage.getItem(this.USER_KEY);
        return userJson ? JSON.parse(userJson) : null;
    }

    private loadToken(): string | null {
        if (typeof localStorage === 'undefined') return null;
        return localStorage.getItem(this.TOKEN_KEY);
    }

    private loadRefreshToken(): string | null {
        if (typeof localStorage === 'undefined') return null;
        return localStorage.getItem(this.REFRESH_TOKEN_KEY);
    }
}
