import { Component, EventEmitter, Output, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MenusService } from '../../../services/menus.service';
import { Menu } from '@frontend/shared/models';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { SelectModule } from 'primeng/select';
import { StatusSelectComponent } from '@frontend/shared/core';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
    selector: 'app-menu-add', standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, InputNumberModule, SelectModule, StatusSelectComponent, ButtonModule, ToastModule],
    providers: [MessageService], templateUrl: './add.component.html', styleUrl: './add.component.css'
})
export class MenuAddComponent implements OnInit {
    @Output() saved = new EventEmitter<void>();
    visible = false; saving = false;
    parentMenus: Menu[] = [];
    formData = { name: '', route: '', icon: '', order: 0, parentId: '', isActive: true };
    constructor(private service: MenusService, private messageService: MessageService) { }
    ngOnInit() { this.loadParentMenus(); }
    loadParentMenus() { this.service.getMenus(1, 100).subscribe({ next: (res) => this.parentMenus = res.menus }); }
    isValid() { return !!this.formData.name; }
    show() { this.formData = { name: '', route: '', icon: '', order: 0, parentId: '', isActive: true }; this.visible = true; }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        if (!this.isValid()) return; this.saving = true;
        this.service.createMenu(this.formData).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Menu created' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Failed to create' }); this.saving = false; }
        });
    }
}
