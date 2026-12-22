// Cay Ocagi: reklam olcumu (Firebase Analytics + Facebook Core), oyun ici olaylar ve cokme kaydi (Crashlytics).
// Pod'lar Editor/COOlcumDependencies.xml ile gelir; yoksa bu dosya bos derlenir.
#import <UIKit/UIKit.h>

#if __has_include(<FirebaseCore/FirebaseCore.h>)
#import <FirebaseCore/FirebaseCore.h>
#define CO_FIREBASE 1
#endif

#if __has_include(<FirebaseAnalytics/FirebaseAnalytics.h>)
#import <FirebaseAnalytics/FirebaseAnalytics.h>
#define CO_ANALITIK 1
#endif

#if __has_include(<FirebaseCrashlytics/FirebaseCrashlytics.h>)
#import <FirebaseCrashlytics/FirebaseCrashlytics.h>
#define CO_COKME 1
#endif

#if __has_include(<FBSDKCoreKit/FBSDKCoreKit.h>)
// FBSDKCoreKit-Swift.h bu iki cercevenin protokollerini kullanir; once onlar gelmeli
#import <AuthenticationServices/AuthenticationServices.h>
#import <SafariServices/SafariServices.h>
#import <FBSDKCoreKit/FBSDKCoreKit.h>
#if __has_include(<FBSDKCoreKit/FBSDKCoreKit-Swift.h>)
#import <FBSDKCoreKit/FBSDKCoreKit-Swift.h>
#endif
#define CO_FACEBOOK 1
#endif

@interface COOlcum : NSObject
@end

@implementation COOlcum
+ (void)load
{
    [[NSNotificationCenter defaultCenter] addObserverForName:UIApplicationDidFinishLaunchingNotification object:nil queue:[NSOperationQueue mainQueue] usingBlock:^(NSNotification *note) {
#ifdef CO_FIREBASE
        if ([FIRApp defaultApp] == nil && [[NSBundle mainBundle] pathForResource:@"GoogleService-Info" ofType:@"plist"] != nil)
            [FIRApp configure];
#endif
#ifdef CO_FACEBOOK
        if ([[NSBundle mainBundle] objectForInfoDictionaryKey:@"FacebookAppID"] != nil)
            [[FBSDKApplicationDelegate sharedInstance] application:[UIApplication sharedApplication] didFinishLaunchingWithOptions:note.userInfo];
#endif
    }];
}
@end

static NSString* COMetin(const char* s) { return s ? ([NSString stringWithUTF8String:s] ?: @"") : @""; }

extern "C"
{
    void CO_Olay(const char* ad, const char* json)
    {
#if defined(CO_FIREBASE) && defined(CO_ANALITIK)
        NSString* a = COMetin(ad);
        id o = [NSJSONSerialization JSONObjectWithData:[COMetin(json) dataUsingEncoding:NSUTF8StringEncoding] options:0 error:nil];
        NSDictionary* p = [o isKindOfClass:[NSDictionary class]] ? (NSDictionary*)o : nil;
        if (a.length == 0) return;
        dispatch_async(dispatch_get_main_queue(), ^{ if ([FIRApp defaultApp] != nil) [FIRAnalytics logEventWithName:a parameters:p]; });
#endif
    }

    void CO_Hata(const char* ad, const char* mesaj, const char* iz)
    {
#if defined(CO_FIREBASE) && defined(CO_COKME)
        if ([FIRApp defaultApp] == nil) return;
        FIRExceptionModel* m = [FIRExceptionModel exceptionModelWithName:COMetin(ad) reason:COMetin(mesaj)];
        NSMutableArray<FIRStackFrame*>* f = [NSMutableArray array];
        for (NSString* s in [COMetin(iz) componentsSeparatedByString:@"\n"])
            if (s.length > 0 && f.count < 60) [f addObject:[FIRStackFrame stackFrameWithSymbol:s file:@"" line:0]];
        m.stackTrace = f;
        [[FIRCrashlytics crashlytics] recordExceptionModel:m];
#endif
    }
}
