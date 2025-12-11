import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WarehouseService } from '../../../../services/warehouse.service';
import { Category } from '@frontend/shared/models';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { SelectModule } from 'primeng/select';
import { StatusSelectComponent } from '@frontend/shared/core';
import { ButtonModule } from 'primeng/button';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';

@Component({ selector: 'app-category-edit', standalone: true, imports: [CommonModule, FormsModule, DialogModule, InputTextModule, TextareaModule, SelectModule, StatusSelectComponent, ButtonModule, ToastModule], providers: [MessageService], templateUrl: './edit.component.html', styleUrl: './edit.component.css' })
export class CategoryEditComponent implements OnInit {
    @Output() saved = new EventEmitter<void>();
    visible = false; saving = false; itemId = ''; parentCategories: Category[] = [];
    formData = { name: '', description: '', parentId: null as string | null, isActive: true };
    constructor(private service: WarehouseService, private messageService: MessageService) { }
    ngOnInit() { this.loadCategories(); }
    loadCategories() { this.service.getCategories(1, 100).subscribe({ next: (res) => this.parentCategories = res.categories.filter(c => c.id !== this.itemId) }); }
    show(item: Category) { this.itemId = item.id; this.formData = { name: item.name, description: item.description || '', parentId: item.parentId || null, isActive: item.isActive }; this.loadCategories(); this.visible = true; }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        if (!this.formData.name.trim()) return;
        this.saving = true;
        this.service.updateCategory(this.itemId, { id: this.itemId, name: this.formData.name, description: this.formData.description || undefined, parentId: this.formData.parentId || undefined, isActive: this.formData.isActive }).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Updated' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Failed' }); this.saving = false; }
        });
    }
}
