import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WarehouseService } from '../../../../services/warehouse.service';
import { Category, Product } from '@frontend/shared/models';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { InputNumberModule } from 'primeng/inputnumber';
import { SelectModule } from 'primeng/select';
import { StatusSelectComponent } from '@frontend/shared/core';
import { ButtonModule } from 'primeng/button';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';

@Component({
    selector: 'app-product-edit',
    standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, TextareaModule, InputNumberModule, SelectModule, StatusSelectComponent, ButtonModule, ToastModule],
    providers: [MessageService],
    templateUrl: './edit.component.html',
    styleUrl: './edit.component.css'
})
export class ProductEditComponent implements OnInit {
    @Output() saved = new EventEmitter<void>();
    visible = false;
    saving = false;
    itemId = '';
    categories: Category[] = [];
    formData = { sku: '', name: '', description: '', categoryId: '', unitPrice: 0, unit: '', barcode: '', isActive: true };

    constructor(private service: WarehouseService, private messageService: MessageService) { }

    ngOnInit() { this.loadCategories(); }
    loadCategories() { this.service.getCategories(1, 100).subscribe({ next: (res) => this.categories = res.categories }); }
    isValid() { return !!this.formData.sku && !!this.formData.name && !!this.formData.categoryId; }

    show(item: Product) {
        this.itemId = item.id;
        this.formData = { sku: item.sku, name: item.name, description: item.description || '', categoryId: item.categoryId, unitPrice: item.unitPrice, unit: item.unit || '', barcode: item.barcode || '', isActive: item.isActive };
        this.visible = true;
    }

    hide() { this.visible = false; }
    onCancel() { this.hide(); }

    onSave() {
        if (!this.isValid()) return;
        this.saving = true;
        this.service.updateProduct(this.itemId, {
            id: this.itemId, sku: this.formData.sku, name: this.formData.name, description: this.formData.description || undefined,
            categoryId: this.formData.categoryId, unitPrice: this.formData.unitPrice,
            unit: this.formData.unit || undefined, barcode: this.formData.barcode || undefined, isActive: this.formData.isActive
        }).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Updated' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Failed' }); this.saving = false; }
        });
    }
}
