import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GroupsService } from '../../../services/groups.service';
import { Group } from '@frontend/shared/models';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
    selector: 'app-group-edit', standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, TextareaModule, ButtonModule, ToastModule],
    providers: [MessageService], templateUrl: './edit.component.html', styleUrl: './edit.component.css'
})
export class GroupEditComponent {
    @Output() saved = new EventEmitter<void>();
    visible = false; saving = false; groupId = '';
    formData = { name: '', description: '' };
    constructor(private service: GroupsService, private messageService: MessageService) { }
    isValid() { return !!this.formData.name; }
    show(group: Group) { this.groupId = group.id; this.formData = { name: group.name, description: group.description || '' }; this.visible = true; }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        if (!this.isValid()) return; this.saving = true;
        this.service.updateGroup(this.groupId, { id: this.groupId, ...this.formData }).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Group updated' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Failed to update' }); this.saving = false; }
        });
    }
}
