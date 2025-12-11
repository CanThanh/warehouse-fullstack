import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { WarehousesService } from '../../../../services/warehouses.service';
import { Warehouse } from '@frontend/shared/models';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { MessageModule } from 'primeng/message';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ToastModule } from 'primeng/toast';
import { TooltipModule } from 'primeng/tooltip';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Card } from 'primeng/card';
import { WarehouseAddComponent } from '../add/add.component';
import { WarehouseEditComponent } from '../edit/edit.component';

@Component({
    selector: 'app-warehouses-list',
    standalone: true,
    imports: [
        CommonModule, TableModule, ButtonModule, TagModule, MessageModule,
        ConfirmDialogModule, ToastModule, TooltipModule, Card,
        WarehouseAddComponent, WarehouseEditComponent
    ],
    providers: [ConfirmationService, MessageService],
    templateUrl: './list.component.html',
    styleUrl: './list.component.css'
})
export class WarehousesListComponent implements OnInit {
    @ViewChild(WarehouseAddComponent) addComponent!: WarehouseAddComponent;
    @ViewChild(WarehouseEditComponent) editComponent!: WarehouseEditComponent;

    warehouses: Warehouse[] = [];
    isLoading = false;
    error: string | null = null;

    constructor(
        private warehousesService: WarehousesService,
        private confirmationService: ConfirmationService,
        private messageService: MessageService
    ) { }

    ngOnInit() { this.loadWarehouses(); }

    getActiveCount() { return this.warehouses.filter(w => w.isActive).length; }
    getInactiveCount() { return this.warehouses.filter(w => !w.isActive).length; }

    loadWarehouses() {
        this.isLoading = true;
        this.error = null;
        this.warehousesService.getWarehouses(1, 100).subscribe({
            next: (res) => { this.warehouses = res.warehouses; this.isLoading = false; },
            error: (err) => { this.error = 'Failed to load'; this.isLoading = false; }
        });
    }

    showAddDialog() { this.addComponent.show(); }
    showEditDialog(item: Warehouse) { this.editComponent.show(item); }
    onSaved() { this.loadWarehouses(); }

    onDelete(id: string) {
        this.confirmationService.confirm({
            message: 'Delete this warehouse?', header: 'Confirm', icon: 'pi pi-exclamation-triangle',
            acceptButtonStyleClass: 'p-button-danger',
            accept: () => {
                this.warehousesService.deleteWarehouse(id).subscribe({
                    next: () => { this.messageService.add({ severity: 'success', summary: 'Deleted' }); this.loadWarehouses(); },
                    error: () => this.messageService.add({ severity: 'error', summary: 'Error' })
                });
            }
        });
    }
}
