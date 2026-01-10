import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AssetService, AssetCategory } from '../../../services/asset.service';
import { TableModule, TableLazyLoadEvent } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { TagModule } from 'primeng/tag';
import { ToastModule } from 'primeng/toast';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Card } from 'primeng/card';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { CategoryAddComponent } from '../add/add.component';
import { CategoryEditComponent } from '../edit/edit.component';

@Component({
    selector: 'app-asset-categories-list',
    standalone: true,
    imports: [CommonModule, FormsModule, TableModule, ButtonModule, InputTextModule, TagModule, ToastModule, ConfirmDialogModule, Card, IconField, InputIcon, CategoryAddComponent, CategoryEditComponent],
    providers: [ConfirmationService, MessageService],
    templateUrl: './list.component.html',
    styleUrl: './list.component.css'
})
export class AssetCategoriesListComponent implements OnInit {
    @ViewChild(CategoryAddComponent) addComponent!: CategoryAddComponent;
    @ViewChild(CategoryEditComponent) editComponent!: CategoryEditComponent;

    categories: AssetCategory[] = [];
    totalCount = 0;
    pageNumber = 1;
    pageSize = 10;
    searchTerm = '';
    isLoading = false;

    constructor(private service: AssetService, private confirmationService: ConfirmationService, private messageService: MessageService) { }

    ngOnInit() { this.loadData(); }

    loadData() {
        this.isLoading = true;
        this.service.getCategories(this.pageNumber, this.pageSize, this.searchTerm).subscribe({
            next: (res) => { this.categories = res.categories; this.totalCount = res.totalCount; this.isLoading = false; },
            error: () => { this.isLoading = false; }
        });
    }

    onSearch(e: Event) { this.searchTerm = (e.target as HTMLInputElement).value; this.pageNumber = 1; this.loadData(); }
    onLazyLoad(e: TableLazyLoadEvent) { this.pageNumber = Math.floor((e.first || 0) / this.pageSize) + 1; this.pageSize = e.rows || 10; this.loadData(); }

    showAdd() { this.addComponent.show(); }
    showEdit(category: AssetCategory) { this.editComponent.show(category); }
    onSaved() { this.loadData(); }

    onDelete(id: string) {
        this.confirmationService.confirm({
            message: 'Bạn có chắc muốn xóa danh mục này?', header: 'Xác nhận xóa', icon: 'pi pi-exclamation-triangle',
            accept: () => {
                this.service.deleteCategory(id).subscribe({
                    next: () => { this.messageService.add({ severity: 'success', detail: 'Đã xóa danh mục' }); this.loadData(); },
                    error: () => this.messageService.add({ severity: 'error', detail: 'Không thể xóa danh mục' })
                });
            }
        });
    }
}
