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
    selector: 'shared-register',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule, RouterLink, ButtonModule, InputTextModule, PasswordModule, MessageModule],
    templateUrl: './register.component.html',
    styleUrls: ['./register.component.css']
})
export class RegisterComponent {
    private readonly fb = inject(FormBuilder);
    private readonly authService = inject(AuthService);
    private readonly router = inject(Router);

    @Input() loginRoute = '/login';

    registerForm: FormGroup;
    loading = false;
    error: string | null = null;
    success: string | null = null;

    constructor() {
        this.registerForm = this.fb.group({
            firstName: ['', [Validators.required]],
            lastName: ['', [Validators.required]],
            email: ['', [Validators.required, Validators.email]],
            password: ['', [Validators.required, Validators.minLength(6)]]
        });
    }

    onSubmit(): void {
        if (this.registerForm.valid) {
            this.loading = true;
            this.error = null;
            this.success = null;

            this.authService.register(this.registerForm.value).subscribe({
                next: () => {
                    this.success = 'Registration successful! Redirecting to login...';
                    setTimeout(() => {
                        this.router.navigate([this.loginRoute]);
                    }, 2000);
                },
                error: (err) => {
                    this.error = err.error?.error || 'Registration failed. Please try again.';
                    this.loading = false;
                }
            });
        }
    }
}
