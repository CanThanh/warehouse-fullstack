import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WarehouseService } from '../../../../services/warehouse.service';
import { Warehouse, Product } from '@frontend/shared/models';
import { DialogModule } from 'primeng/dialog';
import { SelectModule } from 'primeng/select';
import { InputNumberModule } from 'primeng/inputnumber';
import { TextareaModule } from 'primeng/textarea';
import { ButtonModule } from 'primeng/button';
import { MessageService } from 'primeng/api';
import { ToastModule } from 'primeng/toast';

@Component({ selector: 'app-stock-transfer', standalone: true, imports: [CommonModule, FormsModule, DialogModule, SelectModule, InputNumberModule, TextareaModule, ButtonModule, ToastModule], providers: [MessageService], templateUrl: './transfer.component.html', styleUrl: './transfer.component.css' })
export class StockTransferComponent implements OnInit {
    @Output() saved = new EventEmitter<void>();
    visible = false; saving = false; warehouses: Warehouse[] = []; products: Product[] = [];
    formData = { productId: '', fromWarehouseId: '', toWarehouseId: '', quantity: 1, notes: '' };
    constructor(private service: WarehouseService, private messageService: MessageService) { }
    ngOnInit() { this.loadData(); }
    loadData() { this.service.getWarehouses(1, 100).subscribe({ next: (res) => this.warehouses = res.warehouses }); this.service.getProducts(1, 200).subscribe({ next: (res) => this.products = res.products }); }
    isValid() { return !!this.formData.productId && !!this.formData.fromWarehouseId && !!this.formData.toWarehouseId && this.formData.fromWarehouseId !== this.formData.toWarehouseId && this.formData.quantity > 0; }
    show() { this.formData = { productId: '', fromWarehouseId: '', toWarehouseId: '', quantity: 1, notes: '' }; this.visible = true; }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        if (!this.isValid()) return; this.saving = true;
        this.service.transferStock(this.formData.productId, this.formData.fromWarehouseId, this.formData.toWarehouseId, this.formData.quantity, this.formData.notes || undefined).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Stock transferred' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Insufficient stock' }); this.saving = false; }
        });
    }
}
