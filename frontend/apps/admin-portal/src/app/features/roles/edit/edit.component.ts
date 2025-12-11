import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RolesService } from '../../../services/roles.service';
import { Role } from '@frontend/shared/models';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
    selector: 'app-role-edit', standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, TextareaModule, ButtonModule, ToastModule],
    providers: [MessageService], templateUrl: './edit.component.html', styleUrl: './edit.component.css'
})
export class RoleEditComponent {
    @Output() saved = new EventEmitter<void>();
    visible = false; saving = false; roleId = '';
    formData = { name: '', description: '' };
    constructor(private service: RolesService, private messageService: MessageService) { }
    isValid() { return !!this.formData.name; }
    show(role: Role) { this.formData = { name: role.name, description: role.description || '' }; this.visible = true; }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        if (!this.isValid()) return; this.saving = true;
        this.service.updateRole(this.roleId, {
            id: this.roleId, name: this.formData.name, 
            description: this.formData.description || undefined
        }).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Role updated' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Failed to update' }); this.saving = false; }
        });
    }
}
