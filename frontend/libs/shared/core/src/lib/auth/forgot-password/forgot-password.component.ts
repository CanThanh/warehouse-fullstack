import { Component, inject, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../auth.service';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { MessageModule } from 'primeng/message';

@Component({
    selector: 'shared-forgot-password',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule, RouterLink, ButtonModule, InputTextModule, MessageModule],
    templateUrl: './forgot-password.component.html',
    styleUrls: ['./forgot-password.component.css']
})
export class ForgotPasswordComponent {
    private readonly fb = inject(FormBuilder);
    private readonly authService = inject(AuthService);

    @Input() loginRoute = '/login';

    forgotPasswordForm: FormGroup;
    loading = false;
    error: string | null = null;
    success: string | null = null;

    constructor() {
        this.forgotPasswordForm = this.fb.group({
            email: ['', [Validators.required, Validators.email]]
        });
    }

    onSubmit(): void {
        if (this.forgotPasswordForm.valid) {
            this.loading = true;
            this.error = null;
            this.success = null;

            this.authService.forgotPassword(this.forgotPasswordForm.value.email).subscribe({
                next: (response) => {
                    this.success = response.message;
                    this.loading = false;
                },
                error: (err) => {
                    this.error = err.error?.error || 'Failed to send reset email. Please try again.';
                    this.loading = false;
                }
            });
        }
    }
}
