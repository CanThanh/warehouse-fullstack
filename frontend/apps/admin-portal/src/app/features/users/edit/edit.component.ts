import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UsersService } from '../../../services/users.service';
import { User } from '@frontend/shared/models';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { StatusSelectComponent } from '@frontend/shared/core';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
    selector: 'app-user-edit',
    standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, StatusSelectComponent, ButtonModule, ToastModule],
    providers: [MessageService],
    templateUrl: './edit.component.html',
    styleUrl: './edit.component.css'
})
export class UserEditComponent {
    @Output() saved = new EventEmitter<void>();
    visible = false;
    saving = false;
    userId = '';
    formData = { email: '', firstName: '', lastName: '', isActive: true };

    constructor(private service: UsersService, private messageService: MessageService) { }

    isValid() { return !!this.formData.email && !!this.formData.firstName && !!this.formData.lastName; }
    show(user: User) { this.userId = user.id; this.formData = { email: user.email, firstName: user.firstName, lastName: user.lastName, isActive: user.isActive }; this.visible = true; }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        if (!this.isValid()) return;
        this.saving = true;
        this.service.updateUser(this.userId, {
            id: this.userId, email: this.formData.email, firstName: this.formData.firstName,
            lastName: this.formData.lastName, isActive: this.formData.isActive
        }).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'User updated' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Failed to update' }); this.saving = false; }
        });
    }
}
