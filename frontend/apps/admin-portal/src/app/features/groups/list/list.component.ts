import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GroupsService } from '../../../services/groups.service';
import { Group } from '@frontend/shared/models';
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
import { GroupAddComponent } from '../add/add.component';
import { GroupEditComponent } from '../edit/edit.component';

@Component({
    selector: 'app-groups-list',
    standalone: true,
    imports: [CommonModule, FormsModule, TableModule, ButtonModule, InputTextModule, TagModule, ToastModule, ConfirmDialogModule, Card, IconField, InputIcon, GroupAddComponent, GroupEditComponent],
    providers: [ConfirmationService, MessageService],
    templateUrl: './list.component.html',
    styleUrl: './list.component.css'
})
export class GroupsListComponent implements OnInit {
    @ViewChild(GroupAddComponent) addComponent!: GroupAddComponent;
    @ViewChild(GroupEditComponent) editComponent!: GroupEditComponent;

    groups: Group[] = [];
    totalCount = 0;
    pageNumber = 1;
    pageSize = 10;
    searchTerm = '';
    isLoading = false;

    constructor(private service: GroupsService, private confirmationService: ConfirmationService, private messageService: MessageService) { }

    ngOnInit() { this.loadData(); }

    loadData() {
        this.isLoading = true;
        this.service.getGroups(this.pageNumber, this.pageSize, this.searchTerm).subscribe({
            next: (res) => { this.groups = res.groups; this.totalCount = res.totalCount; this.isLoading = false; },
            error: () => { this.isLoading = false; }
        });
    }

    onSearch(e: Event) { this.searchTerm = (e.target as HTMLInputElement).value; this.pageNumber = 1; this.loadData(); }
    onLazyLoad(e: TableLazyLoadEvent) { this.pageNumber = Math.floor((e.first || 0) / this.pageSize) + 1; this.pageSize = e.rows || 10; this.loadData(); }

    showAdd() { this.addComponent.show(); }
    showEdit(group: Group) { this.editComponent.show(group); }
    onSaved() { this.loadData(); }

    onDelete(id: string) {
        this.confirmationService.confirm({
            message: 'Are you sure you want to delete this group?', header: 'Confirm Delete', icon: 'pi pi-exclamation-triangle',
            accept: () => {
                this.service.deleteGroup(id).subscribe({
                    next: () => { this.messageService.add({ severity: 'success', detail: 'Group deleted' }); this.loadData(); },
                    error: () => this.messageService.add({ severity: 'error', detail: 'Failed to delete' })
                });
            }
        });
    }
}
