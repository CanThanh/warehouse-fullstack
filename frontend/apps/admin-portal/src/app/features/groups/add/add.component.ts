import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GroupsService } from '../../../services/groups.service';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
    selector: 'app-group-add', standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, TextareaModule, ButtonModule, ToastModule],
    providers: [MessageService], templateUrl: './add.component.html', styleUrl: './add.component.css'
})
export class GroupAddComponent {
    @Output() saved = new EventEmitter<void>();
    visible = false; saving = false;
    formData = { name: '', description: '' };
    constructor(private service: GroupsService, private messageService: MessageService) { }
    isValid() { return !!this.formData.name; }
    show() { this.formData = { name: '', description: '' }; this.visible = true; }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        if (!this.isValid()) return; this.saving = true;
        this.service.createGroup(this.formData).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Group created' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Failed to create' }); this.saving = false; }
        });
    }
}
