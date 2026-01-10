import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AssetService, Department } from '../../../services/asset.service';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { ToggleSwitchModule } from 'primeng/toggleswitch';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
    selector: 'app-department-edit', standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, TextareaModule, ToggleSwitchModule, ButtonModule, ToastModule],
    providers: [MessageService], templateUrl: './edit.component.html', styleUrl: './edit.component.css'
})
export class DepartmentEditComponent {
    @Output() saved = new EventEmitter<void>();
    visible = false; saving = false; departmentId = '';
    formData = { code: '', name: '', description: '', address: '', phoneNumber: '', email: '', managerName: '', displayOrder: 0, isActive: true };
    constructor(private service: AssetService, private messageService: MessageService) { }
    isValid() { return !!this.formData.code && !!this.formData.name; }
    show(dept: Department) {
        this.departmentId = dept.id;
        this.formData = {
            code: dept.code, name: dept.name, description: dept.description || '', address: dept.address || '',
            phoneNumber: dept.phoneNumber || '', email: dept.email || '', managerName: dept.managerName || '',
            displayOrder: dept.displayOrder, isActive: dept.isActive
        };
        this.visible = true;
    }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        if (!this.isValid()) return; this.saving = true;
        this.service.updateDepartment(this.departmentId, this.formData).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Đã cập nhật phòng ban' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Không thể cập nhật phòng ban' }); this.saving = false; }
        });
    }
}
