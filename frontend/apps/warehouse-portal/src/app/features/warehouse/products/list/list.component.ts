import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WarehouseService } from '../../../../services/warehouse.service';
import { Product } from '@frontend/shared/models';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { InputTextModule } from 'primeng/inputtext';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ToastModule } from 'primeng/toast';
import { TooltipModule } from 'primeng/tooltip';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Card } from 'primeng/card';
import { ProductAddComponent } from '../add/add.component';
import { ProductEditComponent } from '../edit/edit.component';

@Component({
    selector: 'app-products-list',
    standalone: true,
    imports: [CommonModule, FormsModule, TableModule, ButtonModule, TagModule, InputTextModule, ConfirmDialogModule, ToastModule, TooltipModule, Card, ProductAddComponent, ProductEditComponent],
    providers: [ConfirmationService, MessageService],
    templateUrl: './list.component.html',
    styleUrl: './list.component.css'
})
export class ProductsListComponent implements OnInit {
    @ViewChild(ProductAddComponent) addComponent!: ProductAddComponent;
    @ViewChild(ProductEditComponent) editComponent!: ProductEditComponent;

    products: Product[] = [];
    isLoading = false;
    searchTerm = '';

    constructor(private service: WarehouseService, private confirmationService: ConfirmationService, private messageService: MessageService) { }

    ngOnInit() { this.loadData(); }
    getActiveCount() { return this.products.filter(p => p.isActive).length; }
    getInactiveCount() { return this.products.filter(p => !p.isActive).length; }

    loadData() {
        this.isLoading = true;
        this.service.getProducts(1, 100, this.searchTerm).subscribe({
            next: (res) => { this.products = res.products; this.isLoading = false; },
            error: () => { this.isLoading = false; }
        });
    }

    onSearch(event: Event) { this.searchTerm = (event.target as HTMLInputElement).value; this.loadData(); }
    showAddDialog() { this.addComponent.show(); }
    showEditDialog(item: Product) { this.editComponent.show(item); }
    onSaved() { this.loadData(); }

    onDelete(id: string) {
        this.confirmationService.confirm({
            message: 'Delete this product?', header: 'Confirm', icon: 'pi pi-exclamation-triangle', acceptButtonStyleClass: 'p-button-danger',
            accept: () => {
                this.service.deleteProduct(id).subscribe({
                    next: () => { this.messageService.add({ severity: 'success', summary: 'Deleted' }); this.loadData(); },
                    error: () => this.messageService.add({ severity: 'error', summary: 'Error' })
                });
            }
        });
    }
}
