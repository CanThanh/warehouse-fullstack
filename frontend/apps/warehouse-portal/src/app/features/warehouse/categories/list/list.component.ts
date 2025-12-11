import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { WarehouseService } from '../../../../services/warehouse.service';
import { Category } from '@frontend/shared/models';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ToastModule } from 'primeng/toast';
import { TooltipModule } from 'primeng/tooltip';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Card } from 'primeng/card';
import { CategoryAddComponent } from '../add/add.component';
import { CategoryEditComponent } from '../edit/edit.component';

@Component({
    selector: 'app-categories-list',
    standalone: true,
    imports: [CommonModule, TableModule, ButtonModule, TagModule, ConfirmDialogModule, ToastModule, TooltipModule, Card, CategoryAddComponent, CategoryEditComponent],
    providers: [ConfirmationService, MessageService],
    templateUrl: './list.component.html',
    styleUrl: './list.component.css'
})
export class CategoriesListComponent implements OnInit {
    @ViewChild(CategoryAddComponent) addComponent!: CategoryAddComponent;
    @ViewChild(CategoryEditComponent) editComponent!: CategoryEditComponent;
    categories: Category[] = [];
    isLoading = false;

    constructor(private service: WarehouseService, private confirmationService: ConfirmationService, private messageService: MessageService) { }

    ngOnInit() { this.loadData(); }
    getActiveCount() { return this.categories.filter(c => c.isActive).length; }

    loadData() {
        this.isLoading = true;
        this.service.getCategories(1, 100).subscribe({
            next: (res) => { this.categories = res.categories; this.isLoading = false; },
            error: () => { this.isLoading = false; }
        });
    }

    showAddDialog() { this.addComponent.show(); }
    showEditDialog(item: Category) { this.editComponent.show(item); }
    onSaved() { this.loadData(); }

    onDelete(id: string) {
        this.confirmationService.confirm({
            message: 'Delete?', header: 'Confirm', icon: 'pi pi-exclamation-triangle', acceptButtonStyleClass: 'p-button-danger',
            accept: () => {
                this.service.deleteCategory(id).subscribe({
                    next: () => { this.messageService.add({ severity: 'success', summary: 'Deleted' }); this.loadData(); },
                    error: () => this.messageService.add({ severity: 'error', summary: 'Error' })
                });
            }
        });
    }
}
