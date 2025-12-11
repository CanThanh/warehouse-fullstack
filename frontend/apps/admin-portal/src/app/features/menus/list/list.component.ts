import { Component, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MenusService } from '../../../services/menus.service';
import { Menu } from '@frontend/shared/models';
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
import { MenuAddComponent } from '../add/add.component';
import { MenuEditComponent } from '../edit/edit.component';

@Component({
    selector: 'app-menus-list',
    standalone: true,
    imports: [CommonModule, FormsModule, TableModule, ButtonModule, InputTextModule, TagModule, ToastModule, ConfirmDialogModule, Card, IconField, InputIcon, MenuAddComponent, MenuEditComponent],
    providers: [ConfirmationService, MessageService],
    templateUrl: './list.component.html',
    styleUrl: './list.component.css'
})
export class MenusListComponent implements OnInit {
    @ViewChild(MenuAddComponent) addComponent!: MenuAddComponent;
    @ViewChild(MenuEditComponent) editComponent!: MenuEditComponent;

    menus: Menu[] = [];
    totalCount = 0;
    pageNumber = 1;
    pageSize = 10;
    searchTerm = '';
    isLoading = false;

    constructor(private service: MenusService, private confirmationService: ConfirmationService, private messageService: MessageService) { }

    ngOnInit() { this.loadData(); }

    loadData() {
        this.isLoading = true;
        this.service.getMenus(this.pageNumber, this.pageSize, this.searchTerm).subscribe({
            next: (res) => { this.menus = res.menus; this.totalCount = res.totalCount; this.isLoading = false; },
            error: () => { this.isLoading = false; }
        });
    }

    onSearch(e: Event) { this.searchTerm = (e.target as HTMLInputElement).value; this.pageNumber = 1; this.loadData(); }
    onLazyLoad(e: TableLazyLoadEvent) { this.pageNumber = Math.floor((e.first || 0) / this.pageSize) + 1; this.pageSize = e.rows || 10; this.loadData(); }

    showAdd() { this.addComponent.show(); }
    showEdit(menu: Menu) { this.editComponent.show(menu); }
    onSaved() { this.loadData(); }

    onDelete(id: string) {
        this.confirmationService.confirm({
            message: 'Are you sure you want to delete this menu?', header: 'Confirm Delete', icon: 'pi pi-exclamation-triangle',
            accept: () => {
                this.service.deleteMenu(id).subscribe({
                    next: () => { this.messageService.add({ severity: 'success', detail: 'Menu deleted' }); this.loadData(); },
                    error: () => this.messageService.add({ severity: 'error', detail: 'Failed to delete' })
                });
            }
        });
    }
}
