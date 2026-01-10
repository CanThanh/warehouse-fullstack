import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AssetService, WarrantyClaim } from '../../../services/asset.service';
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
import { WarrantyAddComponent } from '../add/add.component';
import { WarrantyEditComponent } from '../edit/edit.component';

@Component({
    selector: 'app-warranty-claims-list',
    standalone: true,
    imports: [CommonModule, FormsModule, TableModule, ButtonModule, InputTextModule, TagModule, ToastModule, ConfirmDialogModule, Card, IconField, InputIcon, WarrantyAddComponent, WarrantyEditComponent],
    providers: [ConfirmationService, MessageService],
    templateUrl: './list.component.html',
    styleUrl: './list.component.css'
})
export class WarrantyClaimsListComponent implements OnInit {
    @ViewChild(WarrantyAddComponent) addComponent!: WarrantyAddComponent;
    @ViewChild(WarrantyEditComponent) editComponent!: WarrantyEditComponent;

    claims: WarrantyClaim[] = [];
    expiringCount = 0;
    totalCount = 0;
    pageNumber = 1;
    pageSize = 10;
    searchTerm = '';
    isLoading = false;
    statusOptions = [
        { label: 'Đang xử lý', value: 0, severity: 'warning' },
        { label: 'Đã hoàn thành', value: 1, severity: 'success' },
        { label: 'Từ chối', value: 2, severity: 'danger' }
    ];

    constructor(private service: AssetService, private confirmationService: ConfirmationService, private messageService: MessageService) { }

    ngOnInit() {
        this.loadData();
        this.loadExpiringCount();
    }

    loadExpiringCount() {
        this.service.getExpiringWarranty(30, 1, 1).subscribe({
            next: (res) => this.expiringCount = res.totalCount || 0,
            error: () => { }
        });
    }

    loadData() {
        this.isLoading = true;
        this.service.getWarrantyClaims(this.pageNumber, this.pageSize, this.searchTerm).subscribe({
            next: (res) => { this.claims = res.claims; this.totalCount = res.totalCount; this.isLoading = false; },
            error: () => { this.isLoading = false; }
        });
    }

    onSearch(e: Event) { this.searchTerm = (e.target as HTMLInputElement).value; this.pageNumber = 1; this.loadData(); }
    onLazyLoad(e: TableLazyLoadEvent) { this.pageNumber = Math.floor((e.first || 0) / this.pageSize) + 1; this.pageSize = e.rows || 10; this.loadData(); }

    showAdd() { this.addComponent.show(); }
    showEdit(claim: WarrantyClaim) { this.editComponent.show(claim); }
    onSaved() { this.loadData(); }

    getStatusInfo(status: number) { return this.statusOptions.find(s => s.value === status) || this.statusOptions[0]; }
    formatCurrency(value: number) { return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(value); }
    formatDate(dateStr: string) { return new Date(dateStr).toLocaleDateString('vi-VN'); }
}
