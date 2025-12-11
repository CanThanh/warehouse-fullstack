import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UsersService } from '../../../services/users.service';
import { User } from '@frontend/shared/models';
import { TableModule, TableLazyLoadEvent } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { AvatarModule } from 'primeng/avatar';
import { TagModule } from 'primeng/tag';
import { ToastModule } from 'primeng/toast';
import { TooltipModule } from 'primeng/tooltip';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Card } from 'primeng/card';
import { IconField } from 'primeng/iconfield';
import { InputIcon } from 'primeng/inputicon';
import { UserAddComponent } from '../add/add.component';
import { UserEditComponent } from '../edit/edit.component';
import { UserPermissionsComponent } from '../permissions/permissions.component';

@Component({
    selector: 'app-users-list',
    standalone: true,
    imports: [CommonModule, FormsModule, TableModule, ButtonModule, InputTextModule, AvatarModule, TagModule, ToastModule, TooltipModule, ConfirmDialogModule, Card, IconField, InputIcon, UserAddComponent, UserEditComponent, UserPermissionsComponent],
    providers: [ConfirmationService, MessageService],
    templateUrl: './list.component.html',
    styleUrl: './list.component.css'
})
export class UsersListComponent implements OnInit {
    @ViewChild(UserAddComponent) addComponent!: UserAddComponent;
    @ViewChild(UserEditComponent) editComponent!: UserEditComponent;
    @ViewChild(UserPermissionsComponent) permissionsComponent!: UserPermissionsComponent;

    users: User[] = [];
    totalCount = 0;
    pageNumber = 1;
    pageSize = 5;
    searchTerm = '';
    isLoading = false;

    constructor(private service: UsersService, private confirmationService: ConfirmationService, private messageService: MessageService) { }

    ngOnInit() { this.loadData(); }

    loadData() {
        this.isLoading = true;
        this.service.getUsers(this.pageNumber, this.pageSize, this.searchTerm).subscribe({
            next: (res) => { this.users = res.users; this.totalCount = res.totalCount; this.isLoading = false; },
            error: () => { this.isLoading = false; }
        });
    }

    getActiveCount() { return this.users.filter(u => u.isActive).length; }
    getInitials(u: User) { return `${u.firstName.charAt(0)}${u.lastName.charAt(0)}`.toUpperCase(); }

    onSearch(e: Event) { this.searchTerm = (e.target as HTMLInputElement).value; this.pageNumber = 1; this.loadData(); }
    onLazyLoad(e: TableLazyLoadEvent) { this.pageNumber = Math.floor((e.first || 0) / this.pageSize) + 1; this.pageSize = e.rows || 10; this.loadData(); }

    showAdd() { this.addComponent.show(); }
    showEdit(user: User) { this.editComponent.show(user); }
    showPermissions(user: User) { this.permissionsComponent.show(user); }
    onSaved() { this.loadData(); }

    onDelete(id: string) {
        this.confirmationService.confirm({
            message: 'Are you sure you want to delete this user?', header: 'Confirm Delete', icon: 'pi pi-exclamation-triangle',
            accept: () => {
                this.service.deleteUser(id).subscribe({
                    next: () => { this.messageService.add({ severity: 'success', detail: 'User deleted' }); this.loadData(); },
                    error: () => this.messageService.add({ severity: 'error', detail: 'Failed to delete' })
                });
            }
        });
    }
}
