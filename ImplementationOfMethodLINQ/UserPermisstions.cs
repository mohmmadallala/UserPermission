using System;
using System.Collections;
using System.Data.Odbc;
using System.Linq;

public class UserPermissions<T>
    where T: Enum
    
{
    private BitArray _permissions;
    public Enum[] EnData { get; private set; }
    private int CountPermission { get; set; } = 0;
    public UserPermissions()
    {
        EnData = Enum.GetValues(typeof(T))
                     .Cast<Enum>()
                     .ToArray();
        _permissions = new BitArray(EnData.Length);
    }
    public bool HasPermission(T p)
    {
        return _permissions[Convert.ToInt32(p)];
    }


    public void GrantPermission(params T[] p)
    {
        if (p == null || p.Length == 0) return;

        foreach (T perm in p)
        {
            int index = Convert.ToInt32(perm);
            if (index < 0) continue;

            if (index >= _permissions.Length)
            {
                _permissions.Length = index + 1;
            }

            _permissions[index] = true;
            CountPermission++;
        }
    }
    public void RevokePermission(params T [] p)
    {
        foreach (var item in p)
        {
            if (HasPermission(item))
            {
                _permissions[Convert.ToInt32(item)] = false;
                CountPermission--;
            }
            else
            {
                Console.WriteLine($"Not Has Permission {item}");
            }
        }
       
    }

    public void TogglePermission(T p)
    {
        int index = Convert.ToInt32(p);
        _permissions[index] = !_permissions[index];
    }

    public void GrantAllPermissions()
    {
        _permissions.SetAll(true);
        CountPermission = _permissions.Count;
    }

    public void RevokeAllPermissions()
    {
        _permissions.SetAll(false);
        CountPermission = 0;
    }
    public void Print(bool Allwoed=false)
    {
        Console.WriteLine("========= "+typeof(T).Name+" =========");
        foreach (T item in Enum.GetValues(typeof(T)))
        {
            if (Allwoed)
            {
                if(HasPermission(item))
                     Console.WriteLine(item + " : " + HasPermission(item));
            }
            else
            {
                Console.WriteLine(item + " : " + HasPermission(item));
            }
        }
    }
    
    public void CommonPermissions(UserPermissions<T> p2)
    {
        BitArray R = new BitArray(this._permissions);
        R.And(p2._permissions);
        var values = Enum.GetValues(typeof(T));
        Console.WriteLine("this is Common Permission");
        for (int i = 0; i < R.Length; i++)
        {
            if (R[i])
            {
                Console.WriteLine(R[i] + " : " + values.GetValue(i));
            }
        }
        
    }

    public int CountPermissionAllowed()
    {
        return CountPermission;
    }
    public override string ToString()
    {
        char[] chars = new char[_permissions.Length];
        for (int i = 0; i < _permissions.Length;i++)
        {
            chars[i] = _permissions[i] ? '1' : '0';
        }
        return new string(chars);
    }
    public string GetNamePermission(int index)
    {
        var values = Enum.GetValues(typeof(T));
        return values.GetValue(index).ToString() ;
    }
}