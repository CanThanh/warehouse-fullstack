import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UsersService } from '../../../services/users.service';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { PasswordModule } from 'primeng/password';
import { StatusSelectComponent } from '@frontend/shared/core';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
    selector: 'app-user-add',
    standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, PasswordModule, StatusSelectComponent, ButtonModule, ToastModule],
    providers: [MessageService],
    templateUrl: './add.component.html',
    styleUrl: './add.component.css'
})
export class UserAddComponent {
    @Output() saved = new EventEmitter<void>();
    visible = false;
    saving = false;
    formData = { email: '', password: '', firstName: '', lastName: '', isActive: true };

    constructor(private service: UsersService, private messageService: MessageService) { }

    isValid() { return !!this.formData.email && !!this.formData.password && !!this.formData.firstName && !!this.formData.lastName; }
    show() { this.formData = { email: '', password: '', firstName: '', lastName: '', isActive: true }; this.visible = true; }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        if (!this.isValid()) return;
        this.saving = true;
        this.service.createUser(this.formData).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'User created' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Failed to create' }); this.saving = false; }
        });
    }
}
