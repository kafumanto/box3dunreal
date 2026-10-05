cmake_minimum_required(VERSION 3.22)

# Thin wrapper that lets Unreal's build pipeline (UnrealBuildTool ->
# Box3DLibrary.Build.cs) compile the vendored `box3d` submodule without editing
# any of its files. Box3DLibrary.Build.cs configures and builds this project on
# demand and links the resulting static library.
project(Box3DUnrealThirdParty LANGUAGES C CXX)

# Static library only. box3d gates its samples/tests/benchmarks/docs on
# PROJECT_IS_TOP_LEVEL, so adding it as a subdirectory here builds *only* the
# `box3d` library target.
set(BUILD_SHARED_LIBS OFF CACHE BOOL "" FORCE)

# Double precision: translation is stored as double so coordinates stay accurate
# far from the origin (open-world sim), while rotation stays float. Determinism is
# preserved (IEEE-754 with no FMA contraction). box3d marks this PUBLIC on its
# target, but our consumer is UnrealBuildTool, not CMake, so Box3DLibrary.Build.cs
# defines BOX3D_DOUBLE_PRECISION on the module too. Both MUST agree or box3d's
# ABI-mismatch link guard (the b3CreateWorld macro) trips on purpose.
# Default only, not FORCE: configuring this project by hand with
# -DBOX3D_DOUBLE_PRECISION=OFF produces a single-precision library for a pre-built
# drop (tell the module with BOX3D_PREBUILT_PRECISION=float).
set(BOX3D_DOUBLE_PRECISION ON CACHE BOOL "Store box3d translation as double")

add_subdirectory(box3d)

option(BOX3D_UNREAL_TESTS "Build the native Box3D test bridge for Unreal Automation" OFF)

if (BOX3D_UNREAL_TESTS)
	set(BOX3D_UPSTREAM_TEST_SOURCES
		box3d/test/test_allocator.c
		box3d/test/test_bitset.c
		box3d/test/test_body.c
		box3d/test/test_body_query.c
		box3d/test/test_collision.c
		box3d/test/test_compound.c
		box3d/test/test_container.c
		box3d/test/test_determinism.c
		box3d/test/test_distance.c
		box3d/test/test_height_field.c
		box3d/test/test_hull.c
		box3d/test/test_id.c
		box3d/test/test_joint.c
		box3d/test/test_large_world.c
		box3d/test/test_manifold.c
		box3d/test/test_math.c
		box3d/test/test_mover.c
		box3d/test/test_name_cache.c
		box3d/test/test_recording.c
		box3d/test/test_shape.c
		box3d/test/test_table.c
		box3d/test/test_world.c
		box3d/shared/benchmarks.c
		box3d/shared/determinism.c
		box3d/shared/human.c
		box3d/shared/overflow_color.c
		box3d/shared/stability.c
		box3d/shared/utils.c
		Box3DTestBridge.c
	)

	add_library(box3d_unreal_tests STATIC ${BOX3D_UPSTREAM_TEST_SOURCES})
	set_target_properties(box3d_unreal_tests PROPERTIES C_STANDARD 17 C_STANDARD_REQUIRED YES)
	target_include_directories(box3d_unreal_tests PRIVATE
		box3d/include
		box3d/src
		box3d/shared
		box3d/test
		${CMAKE_CURRENT_SOURCE_DIR}
	)
	if (BOX3D_DOUBLE_PRECISION)
		target_compile_definitions(box3d_unreal_tests PRIVATE BOX3D_DOUBLE_PRECISION=1)
	endif()

	install(TARGETS box3d_unreal_tests ARCHIVE DESTINATION lib)
	install(FILES Box3DTestBridge.h DESTINATION include)
endif()

if (MSVC)
	# box3d forces the static CRT (/MT) at its top level. Unreal links its
	# modules against the dynamic CRT (/MD), so override the runtime on the
	# imported target to avoid LNK4098 warnings and mismatched-CRT crashes.
	# Setting the target property after add_subdirectory() wins over the value
	# box3d seeded at target-creation time. The generator expression keeps the
	# debug/release CRT aligned with the build configuration.
	set_property(TARGET box3d PROPERTY
		MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>DLL")
	if (TARGET box3d_unreal_tests)
		set_property(TARGET box3d_unreal_tests PROPERTY
			MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>DLL")
	endif()
endif()
