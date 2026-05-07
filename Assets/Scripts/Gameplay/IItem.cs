// interfaces define functions that must be implemented by classes
// that inherit from it
using UnityEngine;

public interface IItem {
    public void Collect(GameObject collector);
}