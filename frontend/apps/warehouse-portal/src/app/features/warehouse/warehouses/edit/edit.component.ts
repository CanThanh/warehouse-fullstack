import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WarehouseService } from '../../../../services/warehouse.service';
import { Warehouse } from '@frontend/shared/models';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { StatusSelectComponent } from '@frontend/shared/core';
import { ButtonModule } from 'primeng/button';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';

@Component({
    selector: 'app-warehouse-edit',
    standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, TextareaModule, StatusSelectComponent, ButtonModule, ToastModule],
    providers: [MessageService],
    templateUrl: './edit.component.html',
    styleUrl: './edit.component.css'
})
export class WarehouseEditComponent {
    @Output() saved = new EventEmitter<void>();
    @Output() cancelled = new EventEmitter<void>();

    visible = false;
    saving = false;
    itemId = '';
    formData = { name: '', location: '', description: '', isActive: true };

    constructor(private service: WarehouseService, private messageService: MessageService) { }

    show(item: Warehouse) {
        this.itemId = item.id;
        this.formData = { name: item.name, location: item.location || '', description: item.description || '', isActive: item.isActive };
        this.visible = true;
    }

    hide() { this.visible = false; }
    onCancel() { this.hide(); this.cancelled.emit(); }

    onSave() {
        if (!this.formData.name.trim()) { this.messageService.add({ severity: 'warn', detail: 'Name required' }); return; }
        this.saving = true;
        this.service.updateWarehouse(this.itemId, {
            id: this.itemId, name: this.formData.name, location: this.formData.location || undefined,
            description: this.formData.description || undefined, isActive: this.formData.isActive
        }).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Updated' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Failed' }); this.saving = false; }
        });
    }
}
