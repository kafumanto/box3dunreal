#pragma once

#ifdef __cplusplus
extern "C" {
#endif

int b3UnrealGetTestCount(void);
const char* b3UnrealGetTestName(int index);
int b3UnrealRunTest(int index);

#ifdef __cplusplus
}
#endif
