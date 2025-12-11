import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserGroupsService, UserGroupDto, GroupUserDto } from '../../services/user-groups.service';
import { GroupsService } from '../../services/groups.service';
import { UsersService } from '../../services/users.service';
import { Group, User } from '@frontend/shared/models';

// PrimeNG Imports
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { Select } from 'primeng/select';
import { TagModule } from 'primeng/tag';
import { ToastModule } from 'primeng/toast';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { AvatarModule } from 'primeng/avatar';
import { MessageService, ConfirmationService } from 'primeng/api';

@Component({
    selector: 'app-user-groups',
    standalone: true,
    imports: [
        CommonModule,
        FormsModule,
        TableModule,
        ButtonModule,
        DialogModule,
        Select,
        TagModule,
        ToastModule,
        ConfirmDialogModule,
        AvatarModule
    ],
    providers: [MessageService, ConfirmationService],
    templateUrl: './user-groups.component.html',
    styleUrl: './user-groups.component.css'
})
export class UserGroupsComponent implements OnInit {
    groups = signal<Group[]>([]);
    users = signal<User[]>([]);
    groupUsers = signal<GroupUserDto[]>([]);
    selectedGroupId = signal<string | null>(null);
    selectedUserId = signal<string | null>(null);
    showAddDialog = signal(false);
    loading = signal(false);

    selectedGroup: Group | null = null;
    selectedUser: User | null = null;

    constructor(
        private userGroupsService: UserGroupsService,
        private groupsService: GroupsService,
        private usersService: UsersService,
        private messageService: MessageService,
        private confirmationService: ConfirmationService
    ) { }

    ngOnInit() {
        this.loadGroups();
        this.loadUsers();
    }

    loadGroups() {
        this.loading.set(true);
        this.groupsService.getGroups().subscribe({
            next: (response) => {
                this.groups.set(response.groups);
                this.loading.set(false);
            },
            error: (error) => {
                console.error('Error loading groups:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load groups' });
                this.loading.set(false);
            }
        });
    }

    loadUsers() {
        this.usersService.getUsers(1, 100).subscribe({
            next: (response) => {
                this.users.set(response.users);
            },
            error: (error) => {
                console.error('Error loading users:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load users' });
            }
        });
    }

    onGroupChange(event: any) {
        if (event.value) {
            this.selectedGroupId.set(event.value.id);
            this.loadGroupUsers(event.value.id);
        } else {
            this.selectedGroupId.set(null);
            this.groupUsers.set([]);
        }
    }

    loadGroupUsers(groupId: string) {
        this.loading.set(true);
        this.userGroupsService.getGroupUsers(groupId).subscribe({
            next: (users) => {
                this.groupUsers.set(users);
                this.loading.set(false);
            },
            error: (error) => {
                console.error('Error loading group users:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to load group users' });
                this.loading.set(false);
            }
        });
    }

    openAddDialog() {
        this.selectedUser = null;
        this.showAddDialog.set(true);
    }

    closeAddDialog() {
        this.showAddDialog.set(false);
        this.selectedUser = null;
        this.selectedUserId.set(null);
    }

    onUserSelect(event: any) {
        if (event.value) {
            this.selectedUserId.set(event.value.id);
        }
    }

    addUserToGroup() {
        const userId = this.selectedUserId();
        const groupId = this.selectedGroupId();

        if (!userId || !groupId) return;

        this.loading.set(true);
        this.userGroupsService.addUserToGroup({ userId, groupId }).subscribe({
            next: () => {
                this.loadGroupUsers(groupId);
                this.closeAddDialog();
                this.messageService.add({ severity: 'success', summary: 'Success', detail: 'User added to group' });
                this.loading.set(false);
            },
            error: (error) => {
                console.error('Error adding user to group:', error);
                this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to add user' });
                this.loading.set(false);
            }
        });
    }

    removeUser(userId: string) {
        const groupId = this.selectedGroupId();
        if (!groupId) return;

        this.confirmationService.confirm({
            message: 'Are you sure you want to remove this user from the group?',
            header: 'Confirm Remove',
            icon: 'pi pi-exclamation-triangle',
            accept: () => {
                this.loading.set(true);
                this.userGroupsService.removeUserFromGroup(userId, groupId).subscribe({
                    next: () => {
                        this.loadGroupUsers(groupId);
                        this.messageService.add({ severity: 'success', summary: 'Success', detail: 'User removed from group' });
                        this.loading.set(false);
                    },
                    error: (error) => {
                        console.error('Error removing user:', error);
                        this.messageService.add({ severity: 'error', summary: 'Error', detail: 'Failed to remove user' });
                        this.loading.set(false);
                    }
                });
            }
        });
    }

    getAvailableUsers(): User[] {
        const assignedUserIds = this.groupUsers().map(gu => gu.userId);
        return this.users().filter(user => !assignedUserIds.includes(user.id));
    }

    getUserName(userId: string): string {
        const user = this.users().find(u => u.id === userId);
        return user ? `${user.firstName} ${user.lastName}` : userId;
    }

    getUserEmail(userId: string): string {
        const user = this.users().find(u => u.id === userId);
        return user?.email || '';
    }
}
