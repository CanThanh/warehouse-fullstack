import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RolesService } from '../../../services/roles.service';
import { Role } from '@frontend/shared/models';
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
import { RoleAddComponent } from '../add/add.component';
import { RoleEditComponent } from '../edit/edit.component';

@Component({
    selector: 'app-roles-list',
    standalone: true,
    imports: [CommonModule, FormsModule, TableModule, ButtonModule, InputTextModule, TagModule, ToastModule, ConfirmDialogModule, Card, IconField, InputIcon, RoleAddComponent, RoleEditComponent],
    providers: [ConfirmationService, MessageService],
    templateUrl: './list.component.html',
    styleUrl: './list.component.css'
})
export class RolesListComponent implements OnInit {
    @ViewChild(RoleAddComponent) addComponent!: RoleAddComponent;
    @ViewChild(RoleEditComponent) editComponent!: RoleEditComponent;

    roles: Role[] = [];
    totalCount = 0;
    pageNumber = 1;
    pageSize = 10;
    searchTerm = '';
    isLoading = false;

    constructor(private service: RolesService, private confirmationService: ConfirmationService, private messageService: MessageService) { }

    ngOnInit() { this.loadData(); }

    loadData() {
        this.isLoading = true;
        this.service.getRoles(this.pageNumber, this.pageSize, this.searchTerm).subscribe({
            next: (res) => { this.roles = res.roles; this.totalCount = res.totalCount; this.isLoading = false; },
            error: () => { this.isLoading = false; }
        });
    }

    onSearch(e: Event) { this.searchTerm = (e.target as HTMLInputElement).value; this.pageNumber = 1; this.loadData(); }
    onLazyLoad(e: TableLazyLoadEvent) { this.pageNumber = Math.floor((e.first || 0) / this.pageSize) + 1; this.pageSize = e.rows || 10; this.loadData(); }

    showAdd() { this.addComponent.show(); }
    showEdit(role: Role) { this.editComponent.show(role); }
    onSaved() { this.loadData(); }

    onDelete(id: string) {
        this.confirmationService.confirm({
            message: 'Are you sure you want to delete this role?', header: 'Confirm Delete', icon: 'pi pi-exclamation-triangle',
            accept: () => {
                this.service.deleteRole(id).subscribe({
                    next: () => { this.messageService.add({ severity: 'success', detail: 'Role deleted' }); this.loadData(); },
                    error: () => this.messageService.add({ severity: 'error', detail: 'Failed to delete' })
                });
            }
        });
    }
}
