import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WarehouseService } from '../../../../services/warehouse.service';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { StatusSelectComponent } from '@frontend/shared/core';
import { ButtonModule } from 'primeng/button';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';

@Component({
    selector: 'app-warehouse-add',
    standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, TextareaModule, StatusSelectComponent, ButtonModule, ToastModule],
    providers: [MessageService],
    templateUrl: './add.component.html',
    styleUrl: './add.component.css'
})
export class WarehouseAddComponent {
    @Output() saved = new EventEmitter<void>();
    @Output() cancelled = new EventEmitter<void>();

    visible = false;
    saving = false;
    formData = { name: '', location: '', description: '', isActive: true };

    constructor(private service: WarehouseService, private messageService: MessageService) { }

    show() { this.formData = { name: '', location: '', description: '', isActive: true }; this.visible = true; }
    hide() { this.visible = false; }
    onCancel() { this.hide(); this.cancelled.emit(); }

    onSave() {
        if (!this.formData.name.trim()) { this.messageService.add({ severity: 'warn', detail: 'Name required' }); return; }
        this.saving = true;
        this.service.createWarehouse({
            name: this.formData.name, location: this.formData.location || undefined,
            description: this.formData.description || undefined, isActive: this.formData.isActive
        }).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Created' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Failed' }); this.saving = false; }
        });
    }
}
