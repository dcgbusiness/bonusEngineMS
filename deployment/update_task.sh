#!/bin/bash
TASK_DEFINITION=$(cat ./deployment/ecs-task.json)

NEW_TASK_INFO=$(aws ecs register-task-definition --region $AWS_DEFAULT_REGION --cli-input-json "$TASK_DEFINITION")
NEW_REVISION=$(echo $NEW_TASK_INFO | jq '.taskDefinition.revision')
aws ecs update-service --cluster "${NAME_PREFIX}-cluster" \
                       --service "${NAME_PREFIX}-bonusenginemanagement-ms" \
                       --task-definition "${NAME_PREFIX}-bonusenginemanagement-ms":${NEW_REVISION}
