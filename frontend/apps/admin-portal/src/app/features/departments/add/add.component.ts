import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AssetService } from '../../../services/asset.service';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { ToggleSwitchModule } from 'primeng/toggleswitch';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
    selector: 'app-department-add', standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, TextareaModule, ToggleSwitchModule, ButtonModule, ToastModule],
    providers: [MessageService], templateUrl: './add.component.html', styleUrl: './add.component.css'
})
export class DepartmentAddComponent {
    @Output() saved = new EventEmitter<void>();
    visible = false; saving = false;
    formData = { code: '', name: '', description: '', address: '', phoneNumber: '', email: '', managerName: '', displayOrder: 0, isActive: true };
    constructor(private service: AssetService, private messageService: MessageService) { }
    isValid() { return !!this.formData.code && !!this.formData.name; }
    show() {
        this.formData = { code: '', name: '', description: '', address: '', phoneNumber: '', email: '', managerName: '', displayOrder: 0, isActive: true };
        this.visible = true;
    }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        if (!this.isValid()) return; this.saving = true;
        this.service.createDepartment(this.formData).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Đã thêm phòng ban' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Không thể thêm phòng ban' }); this.saving = false; }
        });
    }
}
