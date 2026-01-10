import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AssetService, Asset, AssetCategory, Department } from '../../../services/asset.service';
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
import { SelectModule } from 'primeng/select';
import { TooltipModule } from 'primeng/tooltip';
import { AssetAddComponent } from '../add/add.component';
import { AssetEditComponent } from '../edit/edit.component';
import { AssetDetailComponent } from '../detail/detail.component';

@Component({
    selector: 'app-assets-list',
    standalone: true,
    imports: [CommonModule, FormsModule, TableModule, ButtonModule, InputTextModule, TagModule, ToastModule, ConfirmDialogModule, Card, IconField, InputIcon, SelectModule, TooltipModule, AssetAddComponent, AssetEditComponent, AssetDetailComponent],
    providers: [ConfirmationService, MessageService],
    templateUrl: './list.component.html',
    styleUrl: './list.component.css'
})
export class AssetsListComponent implements OnInit {
    @ViewChild(AssetAddComponent) addComponent!: AssetAddComponent;
    @ViewChild(AssetEditComponent) editComponent!: AssetEditComponent;
    @ViewChild(AssetDetailComponent) detailComponent!: AssetDetailComponent;

    assets: Asset[] = [];
    categories: AssetCategory[] = [];
    departments: Department[] = [];
    totalCount = 0;
    pageNumber = 1;
    pageSize = 10;
    searchTerm = '';
    selectedCategoryId: string | null = null;
    selectedDepartmentId: string | null = null;
    isLoading = false;
    statusOptions = [
        { label: 'Đang sử dụng', value: 0, severity: 'success' },
        { label: 'Sửa chữa', value: 1, severity: 'warning' },
        { label: 'Thanh lý', value: 2, severity: 'danger' },
        { label: 'Lưu kho', value: 3, severity: 'info' }
    ];

    constructor(private service: AssetService, private confirmationService: ConfirmationService, private messageService: MessageService) { }

    ngOnInit() {
        this.loadData();
        this.loadFilters();
    }

    loadFilters() {
        this.service.getCategories(1, 100).subscribe(res => this.categories = res.categories);
        this.service.getDepartments(1, 100).subscribe(res => this.departments = res.departments);
    }

    loadData() {
        this.isLoading = true;
        this.service.getAssets(this.pageNumber, this.pageSize, this.searchTerm, this.selectedCategoryId || undefined, this.selectedDepartmentId || undefined).subscribe({
            next: (res) => { this.assets = res.assets; this.totalCount = res.totalCount; this.isLoading = false; },
            error: () => { this.isLoading = false; }
        });
    }

    onSearch(e: Event) { this.searchTerm = (e.target as HTMLInputElement).value; this.pageNumber = 1; this.loadData(); }
    onLazyLoad(e: TableLazyLoadEvent) { this.pageNumber = Math.floor((e.first || 0) / this.pageSize) + 1; this.pageSize = e.rows || 10; this.loadData(); }
    onFilterChange() { this.pageNumber = 1; this.loadData(); }

    showAdd() { this.addComponent.show(); }
    showEdit(asset: Asset) { this.editComponent.show(asset); }
    showDetail(asset: Asset) { this.detailComponent.show(asset); }
    onSaved() { this.loadData(); }

    getStatusInfo(status: number) { return this.statusOptions.find(s => s.value === status) || this.statusOptions[0]; }

    formatCurrency(value: number) { return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(value); }

    onExport() {
        this.service.exportAssets(this.selectedCategoryId || undefined, this.selectedDepartmentId || undefined).subscribe({
            next: (blob) => {
                const url = window.URL.createObjectURL(blob);
                const a = document.createElement('a'); a.href = url; a.download = `assets_${new Date().toISOString().slice(0, 10)}.xlsx`;
                a.click(); window.URL.revokeObjectURL(url);
                this.messageService.add({ severity: 'success', detail: 'Đã xuất Excel thành công' });
            },
            error: () => this.messageService.add({ severity: 'error', detail: 'Không thể xuất Excel' })
        });
    }

    onDelete(id: string) {
        this.confirmationService.confirm({
            message: 'Bạn có chắc muốn xóa tài sản này?', header: 'Xác nhận xóa', icon: 'pi pi-exclamation-triangle',
            accept: () => {
                this.service.deleteAsset(id).subscribe({
                    next: () => { this.messageService.add({ severity: 'success', detail: 'Đã xóa tài sản' }); this.loadData(); },
                    error: () => this.messageService.add({ severity: 'error', detail: 'Không thể xóa tài sản' })
                });
            }
        });
    }
}
