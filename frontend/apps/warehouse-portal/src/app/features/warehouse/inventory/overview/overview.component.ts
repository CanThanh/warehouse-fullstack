import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WarehouseService } from '../../../../services/warehouse.service';
import { Inventory, Warehouse } from '@frontend/shared/models';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { SelectModule } from 'primeng/select';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
import { Card } from 'primeng/card';
import { StockInComponent } from '../stock-in/stock-in.component';
import { StockOutComponent } from '../stock-out/stock-out.component';
import { StockTransferComponent } from '../transfer/transfer.component';

@Component({
    selector: 'app-inventory-overview',
    standalone: true,
    imports: [CommonModule, FormsModule, TableModule, ButtonModule, TagModule, SelectModule, ToastModule, Card, StockInComponent, StockOutComponent, StockTransferComponent],
    providers: [MessageService],
    templateUrl: './overview.component.html',
    styleUrl: './overview.component.css'
})
export class InventoryOverviewComponent implements OnInit {
    @ViewChild(StockInComponent) stockInComponent!: StockInComponent;
    @ViewChild(StockOutComponent) stockOutComponent!: StockOutComponent;
    @ViewChild(StockTransferComponent) transferComponent!: StockTransferComponent;

    inventories: Inventory[] = [];
    warehouses: Warehouse[] = [];
    selectedWarehouse: string | null = null;
    isLoading = false;

    constructor(private service: WarehouseService, private messageService: MessageService) { }

    ngOnInit() { this.loadWarehouses(); this.loadData(); }
    loadWarehouses() { this.service.getWarehouses(1, 100).subscribe({ next: (res) => this.warehouses = res.warehouses }); }
    loadData() {
        this.isLoading = true;
        this.service.getInventory(this.selectedWarehouse || undefined, 1, 100).subscribe({
            next: (res) => { this.inventories = res.inventories; this.isLoading = false; },
            error: () => { this.isLoading = false; }
        });
    }

    getTotalItems() { return this.inventories.reduce((sum, i) => sum + i.quantity, 0); }
    getLowStockCount() { return this.inventories.filter(i => i.quantity <= i.minQuantity).length; }
    getStockStatus(inv: Inventory) { return inv.quantity <= inv.minQuantity ? 'Low' : 'Normal'; }
    getStockSeverity(inv: Inventory): 'success' | 'danger' { return inv.quantity <= inv.minQuantity ? 'danger' : 'success'; }

    showStockIn() { this.stockInComponent.show(); }
    showStockOut() { this.stockOutComponent.show(); }
    showTransfer() { this.transferComponent.show(); }
    onSaved() { this.loadData(); }
}
