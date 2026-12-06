import type { RoleListDto } from '../types'

interface RoleSelectorProps {
  idPrefix: string
  roles: RoleListDto[]
  selectedRoleIds: string[]
  onChange: (selectedRoleIds: string[]) => void
}

export function RoleSelector({ idPrefix, roles, selectedRoleIds, onChange }: RoleSelectorProps) {
  return (
    <fieldset className="user-role-options">
      <legend>角色</legend>
      {roles.length === 0 ? (
        <p className="user-role-empty">暂无可分配角色。</p>
      ) : (
        <div className="user-role-option-list">
          {roles.map((role) => {
            const roleId = String(role.id)
            const inputId = `${idPrefix}-role-${roleId}`

            return (
              <label className="user-role-option" htmlFor={inputId} key={roleId}>
                <input
                  checked={selectedRoleIds.includes(roleId)}
                  id={inputId}
                  onChange={(event) => {
                    onChange(event.target.checked
                      ? [...selectedRoleIds, roleId]
                      : selectedRoleIds.filter((selectedId) => selectedId !== roleId))
                  }}
                  type="checkbox"
                  value={roleId}
                />
                <span>
                  <strong>{role.roleName}</strong>
                  {role.description && <small>{role.description}</small>}
                </span>
              </label>
            )
          })}
        </div>
      )}
    </fieldset>
  )
}
