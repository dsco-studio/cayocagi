// Cay Ocagi: yerel bildirim (gunun cayi hatirlatmasi) ve iCloud anahtar-deger kayit yedegi.
// Sunucu yok, veri toplanmaz: bildirim cihazda zamanlanir, kayit kullanicinin kendi iCloud hesabinda durur.
#import <Foundation/Foundation.h>
#import <UserNotifications/UserNotifications.h>

static NSString* COPushId(int i) { return i <= 0 ? @"co_daily" : [NSString stringWithFormat:@"co_daily%d", i]; }
static const int kSlots = 3;

extern "C" {

void _COPushRequest()
{
    UNUserNotificationCenter* c = [UNUserNotificationCenter currentNotificationCenter];
    [c requestAuthorizationWithOptions:(UNAuthorizationOptionAlert | UNAuthorizationOptionSound)
                     completionHandler:^(BOOL granted, NSError* _Nullable error) {}];
}

void _COPushSchedule(int slot, double seconds, const char* title, const char* body)
{
    UNUserNotificationCenter* c = [UNUserNotificationCenter currentNotificationCenter];
    [c removePendingNotificationRequestsWithIdentifiers:@[COPushId(slot)]];
    if (seconds < 60) return;
    UNMutableNotificationContent* m = [[UNMutableNotificationContent alloc] init];
    m.title = [NSString stringWithUTF8String:(title ? title : "")];
    m.body = [NSString stringWithUTF8String:(body ? body : "")];
    m.sound = [UNNotificationSound defaultSound];
    UNTimeIntervalNotificationTrigger* t = [UNTimeIntervalNotificationTrigger triggerWithTimeInterval:seconds repeats:NO];
    UNNotificationRequest* r = [UNNotificationRequest requestWithIdentifier:COPushId(slot) content:m trigger:t];
    [c addNotificationRequest:r withCompletionHandler:nil];
}

void _COPushCancel()
{
    NSMutableArray* a = [NSMutableArray array];
    for (int i = 0; i < kSlots; i++) [a addObject:COPushId(i)];
    [[UNUserNotificationCenter currentNotificationCenter] removePendingNotificationRequestsWithIdentifiers:a];
}

// ---- iCloud anahtar-deger deposu ----
void _COCloudSet(const char* json)
{
    if (!json) return;
    NSUbiquitousKeyValueStore* s = [NSUbiquitousKeyValueStore defaultStore];
    [s setString:[NSString stringWithUTF8String:json] forKey:@"co_save"];
    [s synchronize];
}

char* _COCloudGet()
{
    NSUbiquitousKeyValueStore* s = [NSUbiquitousKeyValueStore defaultStore];
    [s synchronize];
    NSString* v = [s stringForKey:@"co_save"];
    if (v == nil) return NULL;
    const char* u = [v UTF8String];
    char* r = (char*)malloc(strlen(u) + 1);
    strcpy(r, u);
    return r;   // Unity (IL2CPP) string donusumunde serbest birakir
}

}
