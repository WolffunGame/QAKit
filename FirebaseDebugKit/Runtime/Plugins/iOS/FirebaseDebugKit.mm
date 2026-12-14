// Called by FirebaseDebugKit.cs at SubsystemRegistration, before the game creates its FirebaseApp.
// Firebase reads these user defaults when it starts; the value stays in the app's preferences until the app is
// deleted, so a later build installed over this one keeps debug mode on (see the package README).
#import <Foundation/Foundation.h>

extern "C" void FirebaseDebugKit_SetUserDefaultTrue(const char *key)
{
    if (key == NULL) return;

    @autoreleasepool
    {
        NSString *name = [NSString stringWithUTF8String:key];
        [[NSUserDefaults standardUserDefaults] setBool:YES forKey:name];
    }
}

// Called when the kit stays off, so a QA build without debug mode does not inherit it from an earlier QA build.
extern "C" void FirebaseDebugKit_RemoveUserDefault(const char *key)
{
    if (key == NULL) return;

    @autoreleasepool
    {
        NSString *name = [NSString stringWithUTF8String:key];
        [[NSUserDefaults standardUserDefaults] removeObjectForKey:name];
    }
}
