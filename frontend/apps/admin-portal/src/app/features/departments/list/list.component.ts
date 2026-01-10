import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AssetService, Department } from '../../../services/asset.service';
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
import { DepartmentAddComponent } from '../add/add.component';
import { DepartmentEditComponent } from '../edit/edit.component';

@Component({
    selector: 'app-departments-list',
    standalone: true,
    imports: [CommonModule, FormsModule, TableModule, ButtonModule, InputTextModule, TagModule, ToastModule, ConfirmDialogModule, Card, IconField, InputIcon, DepartmentAddComponent, DepartmentEditComponent],
    providers: [ConfirmationService, MessageService],
    templateUrl: './list.component.html',
    styleUrl: './list.component.css'
})
export class DepartmentsListComponent implements OnInit {
    @ViewChild(DepartmentAddComponent) addComponent!: DepartmentAddComponent;
    @ViewChild(DepartmentEditComponent) editComponent!: DepartmentEditComponent;

    departments: Department[] = [];
    totalCount = 0;
    pageNumber = 1;
    pageSize = 10;
    searchTerm = '';
    isLoading = false;

    constructor(private service: AssetService, private confirmationService: ConfirmationService, private messageService: MessageService) { }

    ngOnInit() { this.loadData(); }

    loadData() {
        this.isLoading = true;
        this.service.getDepartments(this.pageNumber, this.pageSize, this.searchTerm).subscribe({
            next: (res) => { this.departments = res.departments; this.totalCount = res.totalCount; this.isLoading = false; },
            error: () => { this.isLoading = false; }
        });
    }

    onSearch(e: Event) { this.searchTerm = (e.target as HTMLInputElement).value; this.pageNumber = 1; this.loadData(); }
    onLazyLoad(e: TableLazyLoadEvent) { this.pageNumber = Math.floor((e.first || 0) / this.pageSize) + 1; this.pageSize = e.rows || 10; this.loadData(); }

    showAdd() { this.addComponent.show(); }
    showEdit(department: Department) { this.editComponent.show(department); }
    onSaved() { this.loadData(); }

    onDelete(id: string) {
        this.confirmationService.confirm({
            message: 'Bạn có chắc muốn xóa phòng ban này?', header: 'Xác nhận xóa', icon: 'pi pi-exclamation-triangle',
            accept: () => {
                this.service.deleteDepartment(id).subscribe({
                    next: () => { this.messageService.add({ severity: 'success', detail: 'Đã xóa phòng ban' }); this.loadData(); },
                    error: () => this.messageService.add({ severity: 'error', detail: 'Không thể xóa phòng ban' })
                });
            }
        });
    }
}
