import { Component, inject, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../auth.service';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { PasswordModule } from 'primeng/password';
import { MessageModule } from 'primeng/message';

@Component({
    selector: 'shared-login',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule, RouterLink, ButtonModule, InputTextModule, PasswordModule, MessageModule],
    templateUrl: './login.component.html',
    styleUrls: ['./login.component.css']
})
export class LoginComponent {
    private readonly fb = inject(FormBuilder);
    private readonly authService = inject(AuthService);
    private readonly router = inject(Router);

    @Input() registerRoute = '/register';
    @Input() forgotPasswordRoute = '/forgot-password';
    @Input() redirectAfterLogin = '/';

    loginForm: FormGroup;
    loading = false;
    error: string | null = null;

    constructor() {
        this.loginForm = this.fb.group({
            email: ['', [Validators.required, Validators.email]],
            password: ['', [Validators.required, Validators.minLength(6)]]
        });
    }

    onSubmit(): void {
        if (this.loginForm.valid) {
            this.loading = true;
            this.error = null;

            this.authService.login(this.loginForm.value).subscribe({
                next: () => {
                    this.router.navigate([this.redirectAfterLogin]);
                },
                error: (err) => {
                    this.error = err.error?.error || 'Login failed. Please try again.';
                    this.loading = false;
                }
            });
        }
    }
}
